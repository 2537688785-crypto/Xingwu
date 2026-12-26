using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading.Tasks;

[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]class Devices{}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Enumerator{
 void Skip();
 void GetDefaultAudioEndpoint(int flow,int role,out Endpoint device);
}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Endpoint{
 void Activate(ref Guid id,uint context,IntPtr parameters,[MarshalAs(UnmanagedType.IUnknown)]out object instance);
}
[ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Meter{void GetPeakValue(out float peak);}
class OutputLevel:IDisposable{
 Meter meter;DateTime next;
 public void Dispose(){if(meter!=null){Marshal.ReleaseComObject(meter);meter=null;}}
 public float Sample(){
 try{
 if(DateTime.UtcNow>=next){
 next=DateTime.UtcNow.AddSeconds(6);
 var devices=(Enumerator)new Devices();Endpoint device=null;
 try{devices.GetDefaultAudioEndpoint(0,1,out device);Guid id=typeof(Meter).GUID;object obj;device.Activate(ref id,23,IntPtr.Zero,out obj);Dispose();meter=(Meter)obj;}
 finally{if(device!=null)Marshal.ReleaseComObject(device);Marshal.ReleaseComObject(devices);}
 }
 float peak;if(meter==null)return -1;meter.GetPeakValue(out peak);return peak;
 }catch{Dispose();return -1;}
 }
}
class Now{
 public string title="",artist="",id="";public bool playing,refresh,hasTime; public double position,speed=1;public Bitmap cover;
 static object Prop(object obj,string name){return obj.GetType().GetProperty(name).GetValue(obj,null);}
 public static Bitmap Thumbnail(object reference){
 object random=Music.Run(Type.GetType("Windows.Storage.Streams.IRandomAccessStreamReference, Windows.Storage.Streams, ContentType=WindowsRuntime"),reference,"OpenReadAsync");
 try{
 var asStream=typeof(WindowsRuntimeStreamExtensions).GetMethods().Single(m=>m.Name=="AsStreamForRead"&&m.GetParameters().Length==1);
 using(var stream=(Stream)asStream.Invoke(null,new[]{random}))
 using(var mem=new MemoryStream()){
 var buf=new byte[32768];int n;while((n=stream.Read(buf,0,buf.Length))>0){if(mem.Length+n>8388608)return null;mem.Write(buf,0,n);}
 mem.Position=0;using(var img=Image.FromStream(mem)){
 int size=Math.Min(img.Width,img.Height);var art=new Bitmap(192,192);
 using(var g=Graphics.FromImage(art)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(img,new Rectangle(0,0,192,192),(img.Width-size)/2,(img.Height-size)/2,size,size,GraphicsUnit.Pixel);}return art;}
 }
 }finally{var d=random as IDisposable;if(d!=null)d.Dispose();}
 }
 public static Now Read(object manager,string previous,int mode){
 var result=new Now();
 var s=Music.Manager.GetMethod("GetCurrentSession").Invoke(manager,null);
 if(mode!=2){
    object match=null;
    var sessions=(System.Collections.IEnumerable)Music.Manager.GetMethod("GetSessions").Invoke(manager,null);
    foreach(object candidate in sessions){
        try{
            if(!PlayerMeters.Accept(Prop(candidate,"SourceAppUserModelId") as string,mode))continue;
            var status=candidate.GetType().GetMethod("GetPlaybackInfo").Invoke(candidate,null);
            if(Prop(status,"PlaybackStatus").ToString()=="Playing"){match=candidate;break;}
        }catch{}
    }
    s=match;
 }
 if(s==null)return result;
 var t=Music.Manager.GetMethod("GetCurrentSession").ReturnType;
 var info=t.GetMethod("GetPlaybackInfo").Invoke(s,null);
 result.playing=Prop(info,"PlaybackStatus").ToString()=="Playing";
 try{
 var timeline=t.GetMethod("GetTimelineProperties").Invoke(s,null);
 var end=(TimeSpan)Prop(timeline,"EndTime");
 result.position=((TimeSpan)Prop(timeline,"Position")).TotalMilliseconds;result.hasTime=end.TotalSeconds>0;
 var rate=Prop(info,"PlaybackRate");if(rate!=null)result.speed=Convert.ToDouble(rate);
 if(result.playing){var age=(DateTimeOffset.UtcNow-(DateTimeOffset)Prop(timeline,"LastUpdatedTime")).TotalMilliseconds;if(age>0&&age+result.position<=end.TotalMilliseconds+2000)result.position+=age*result.speed;}
 }catch{}
 var data=Music.Run(t,s,"TryGetMediaPropertiesAsync");
 result.title=Prop(data,"Title") as string??"";result.artist=Prop(data,"Artist") as string??"";
 result.id=Prop(s,"SourceAppUserModelId")+"|"+result.title+"|"+result.artist+"|"+Prop(data,"AlbumTitle");
 if(previous!=result.id){
 result.refresh=true;var thumb=Prop(data,"Thumbnail");
 if(thumb!=null)try{result.cover=Thumbnail(thumb);}catch{}
 }
 return result;
 }
}
partial class Island{
 readonly OutputLevel output=new OutputLevel();
 Timer barsTimer=new Timer{Interval=38};
 float[] band=new float[9];float phase;
 bool live,playing;DateTime lastPeak,retry,artRetry;string artist="",key="";Bitmap art;int tint=0x73efd3;
 void InitWave(){
 barsTimer.Tick+=delegate{Animate(cfg.SourceMode==2?output.Sample():players.Sample(cfg.SourceMode,cfg.Eco));};
 VisibleChanged+=delegate{barsTimer.Enabled=Visible&&cfg.Music;if(!Visible)players.Dispose();};
 Disposed+=delegate{barsTimer.Dispose();players.Dispose();output.Dispose();if(art!=null)art.Dispose();};
 }
 void Animate(float peak){
 var time=DateTime.UtcNow;if(peak>.0015f)lastPeak=time;
 bool active=playing||time-lastPeak<TimeSpan.FromSeconds(2);
 if(!active&&!live){barsTimer.Interval=cfg.Eco?300:130;return;}barsTimer.Interval=cfg.Eco?55:38;
 live=active;phase+=.43f;
 float amp=peak<0?(playing?.38f:0):Math.Min(1f,(float)Math.Sqrt(peak)*1.5f);
 for(int j=0;j<band.Length;j++){
 float v=amp*(float)(.55+.36*Math.Sin(phase+j*1.73)+.09*Math.Cos(phase*.61+j*2.4));
 band[j]+=(v-band[j])*(v>band[j]?.83f:.55f);
 }
 Invalidate(new Rectangle(0,0,Width,compact));
 }
 static int Accent(Bitmap b){
 Color selected=Color.Aquamarine;double best=0;
 for(int y=4;y<b.Height;y+=8)for(int x=4;x<b.Width;x+=8){
 Color c=b.GetPixel(x,y);double score=c.GetSaturation()*(1-Math.Abs(c.GetBrightness()-.56));
 if(score>best){best=score;selected=c;}}
 return ((85+selected.R*2/3)<<16)|((85+selected.G*2/3)<<8)|(85+selected.B*2/3);
 }
 async void Song(){
 if(waiting||DateTime.UtcNow<retry)return;waiting=true;int revision=generation;
 try{
 string previous=art==null&&DateTime.UtcNow>=artRetry?"":key;
 int mode=cfg.SourceMode;var item=await Task.Run(delegate{
 if(manager==null)manager=Music.Run(Music.Manager,null,"RequestAsync");
 return Now.Read(manager,previous,mode);});
 if(IsDisposed||revision!=generation||!Visible){if(item.cover!=null)item.cover.Dispose();return;}
 if(mode!=2&&!item.playing&&playing){lastPeak=DateTime.MinValue;live=false;}Sync(item);playing=item.playing;track=item.title;artist=item.artist;
 if(item.refresh||item.id!=key){
 if(art!=null)art.Dispose();art=item.cover;key=item.id;artRetry=DateTime.UtcNow.AddSeconds(10);tint=art==null?0x73efd3:Accent(art);
 }
 Invalidate();
 }catch{timeline=false;if(!manual)clock.Stop();playing=false;manager=null;track=artist=key="";if(art!=null)art.Dispose();art=null;tint=0x73efd3;retry=DateTime.UtcNow.AddSeconds(12);}
 finally{waiting=false;}
 }
 void Player(Graphics g){
 float h=compact,side=h*.76f,x=h*.19f,y=(h-side)/2;
 if(art!=null){
 var state=g.Save();using(var clip=UI.Round(x,y,side,side,h*.15f))g.SetClip(clip,CombineMode.Intersect);
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(art,x,y,side,side);g.Restore(state);
 }else{
 Skin.Gradient(g,0x4952bd,0x139e97,x,y,side,side,h*.15f);
 UI.Icon(g,0xe8d6,x,y,side,side*.58f,0xffffff);
 }
 float l=h*1.17f,w=Width-l-h*1.65f;
 Shine(g,track.Length==0?(cfg.SourceMode==1?"酷狗音乐":"正在播放"):track,l,h*.065f,w,h*.48f,h*.315f,0xffffff,true);
 UI.Txt(g,artist.Length>0?artist:track.Length==0&&cfg.SourceMode==2?"系统音频":"媒体播放",l,h*.49f,w,h*.4f,h*.245f,0xacacb3);
 for(int j=0;j<band.Length;j++){
 float bh=h*(.08f+.64f*band[j]);float bw=h*.078f;
 UI.Fill(g,tint,Width-h*1.44f+j*h*.14f,(h-bh)/2,bw,bh,bw/2);
 }
 }
}
