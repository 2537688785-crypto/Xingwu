#if TEST
using System;
using System.Drawing;
using System.IO;
using System.Linq;
partial class Island{
 public void Probe(){
 Console.WriteLine("Session API probe: "+players.Sample(0,true)+" available="+players.Available);
 if(PlayerMeters.Accept("wallpaper64",0)||PlayerMeters.Accept("masterwallpaper",0)||PlayerMeters.Accept("chrome",0)||!PlayerMeters.Accept("KuGou.exe",0)||PlayerMeters.Accept("Spotify",1)||!PlayerMeters.Accept("Spotify",0)||!PlayerMeters.Accept("wallpaper64",2))throw new Exception("audio source");
 playing=false;live=false;lastPeak=DateTime.MinValue;Animate(0);if(live)throw new Exception("silence");
 Animate(.3f);if(!live)throw new Exception("music");
 lastPeak=DateTime.UtcNow.AddSeconds(-3);Animate(0);if(live)throw new Exception("pause");
 Console.WriteLine("PASS music filter and idle state");
 try{
 var managerTest=Music.Run(Music.Manager,null,"RequestAsync");Console.WriteLine("media OK");
 }catch(Exception e){Console.WriteLine(e.GetBaseException().Message);}
 if(Environment.GetEnvironmentVariable("XINGWU_PREVIEW")=="1"){
  string originalCpu=cpu,originalNet=net;cpu="CPU 18%";net="↓ 3.6 MB/s";Directory.CreateDirectory("Frames");
  for(int frame=0;frame<60;frame++){demoPhase=frame*Math.PI/30;Preview("Frames/f"+frame.ToString("D2"));}
  demoPhase=-1;net=originalNet;cpu=originalCpu;
 }
 Preview("idle");byte[] test=new byte[27];test[0]=7;test[1]=25;test[3]=45;test[4]=32;test[6]=0xf6;if(Decode(test)!=60)throw new Exception();test[6]=0xff;if(Decode(test)!=-1)throw new Exception();MaxBanner("扫描受限");System.Threading.Thread.Sleep(210);Preview("Max61");notice="";motion.Stop();
 Console.WriteLine("Volume available "+(levels.Read()>=-1));
 foreach(var k in new[]{"BluetoothDevice","BluetoothLEDevice"})try{Radio.Connected(k);Console.WriteLine(k+" OK");}catch(Exception e){Console.WriteLine(e.GetBaseException());}
 lyrics=new Lines("[00:00.00]歌词同步演示  ·  星坞\\n[00:01.50][00:05.00]下一行".Replace("\\n","\n"));
 if(lyrics.At(1500)!="下一行"||lyrics.At(5000)!="下一行"||lyrics.At(1499)=="下一行")throw new Exception();
 lastLine=Line();lyricMotion.Start();System.Threading.Thread.Sleep(260);Preview("Lyrics6");ClearLyric();
 ShowVolume(66);progress=.66f;System.Threading.Thread.Sleep(190);Preview("Volume6");
 ShowDevice(new Radio{name="蓝牙耳机",battery=82},true);System.Threading.Thread.Sleep(190);Preview("Bluetooth6");notice="";motion.Stop();track="夜航  ·  演示";artist="星坞";playing=true;
 for(int j=0;j<20;j++)Animate(.25f);
 Preview("default");
 try{
 using(var data=new MemoryStream(File.ReadAllBytes("box.ico"))){
 data.Position=22;using(var b=new Bitmap(data))using(var input=new MemoryStream()){
 b.Save(input,System.Drawing.Imaging.ImageFormat.Png);input.Position=0;
 var stream=Activator.CreateInstance(Type.GetType("Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType=WindowsRuntime"));var dest=(Stream)typeof(WindowsRuntimeStreamExtensions).GetMethods().Single(m=>m.Name=="AsStream"&&m.GetParameters().Length==1).Invoke(null,new[]{stream});input.CopyTo(dest);dest.Flush();dest.Position=0;
 var t=Type.GetType("Windows.Storage.Streams.RandomAccessStreamReference, Windows.Storage.Streams, ContentType=WindowsRuntime");
 var reference=t.GetMethod("CreateFromStream").Invoke(null,new[]{stream});
 art=Now.Thumbnail(reference);tint=Accent(art);Console.WriteLine(art.Size);
 }}}
 catch(Exception e){Console.WriteLine(e.GetBaseException());}
 maxConnected=true;MaxReading(70,false,true,true);System.Threading.Thread.Sleep(470);Preview("Connect62");MaxReading(70,true,true,true);System.Threading.Thread.Sleep(470);Preview("Charge62");notice="";LayoutIsland(1);Preview("Blue62");LayoutIsland(0);MaxReading(20,false,true,false);if(!lowShown)throw new Exception();received=DateTime.UtcNow.AddMinutes(-3);if(Fresh)throw new Exception();StopMax();
 }
 void Preview(string name){using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,ClientRectangle);b.Save(name+".png");}}
}
#endif
