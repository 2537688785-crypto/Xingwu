using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
[ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface MasterVolume{
 void Register();void Unregister();void Count();void SetDb();void SetScalar();void GetDb();
 void GetMasterVolumeLevelScalar(out float level);
 void SetChannelDb();void SetChannel();void GetChannelDb();void GetChannel();void SetMute();
 void GetMute([MarshalAs(UnmanagedType.Bool)]out bool mute);
}
class Levels:IDisposable{
 MasterVolume master;DateTime next;
 public void Dispose(){if(master!=null)Marshal.ReleaseComObject(master);master=null;}
 public int Read(){
 try{
 if(DateTime.UtcNow>=next){
 next=DateTime.UtcNow.AddSeconds(4);
 var devices=(Enumerator)new Devices();Endpoint device=null;
 try{devices.GetDefaultAudioEndpoint(0,1,out device);Guid id=typeof(MasterVolume).GUID;object obj;device.Activate(ref id,23,IntPtr.Zero,out obj);Dispose();master=(MasterVolume)obj;}
 finally{if(device!=null)Marshal.ReleaseComObject(device);Marshal.ReleaseComObject(devices);}
 }
 if(master==null)return -2;
 float v;bool mute;master.GetMasterVolumeLevelScalar(out v);master.GetMute(out mute);return mute?-1:(int)Math.Round(v*100);
 }catch{Dispose();return -2;}
 }
}
class Radio{
 public string name;public int battery=-1;
 public static Dictionary<string,Radio> Connected(string kind){
 var t=Type.GetType("Windows.Devices.Bluetooth."+kind+", Windows.Devices.Bluetooth, ContentType=WindowsRuntime",true);
 var selector=t.GetMethod("GetDeviceSelectorFromConnectionStatus");
 var query=selector.Invoke(null,new[]{Enum.Parse(selector.GetParameters()[0].ParameterType,"Connected")});
 var di=Type.GetType("Windows.Devices.Enumeration.DeviceInformation, Windows.Devices.Enumeration, ContentType=WindowsRuntime",true);
 var method=di.GetMethods().Single(m=>m.Name=="FindAllAsync"&&m.GetParameters().Length==2&&m.GetParameters()[0].ParameterType==typeof(string));
 const string prop="System.Devices.BatteryLife";
 var op=method.Invoke(null,new object[]{query,new string[]{prop}});
 var collection=(System.Collections.IEnumerable)Music.Result(method,op);
 var map=new Dictionary<string,Radio>();
 foreach(object d in collection){
 var id=(string)di.GetProperty("Id").GetValue(d,null);
 var r=new Radio{name=(string)di.GetProperty("Name").GetValue(d,null)};
 if(string.IsNullOrWhiteSpace(r.name))r.name="蓝牙设备";
 try{var props=(IReadOnlyDictionary<string,object>)di.GetProperty("Properties").GetValue(d,null);object value;if(props.TryGetValue(prop,out value)&&value!=null){int b=Convert.ToInt32(value);if(b>=0&&b<=100)r.battery=b;}}catch{}
 map[id]=r;
 }
 return map;
 }
}
class Lines{
 public SortedList<int,string> rows=new SortedList<int,string>();
 public Lines(string text){
 var match=Regex.Match(text,@"(?i)\[offset:\s*([+-]?\d+)\]");int offset;int.TryParse(match.Groups[1].Value,out offset);
 const string tag=@"\[(\d{1,3}):([0-5]\d)(?:[.:](\d{1,3}))?\]";
 foreach(string s in text.Split('\n')){
 string line=Regex.Replace(s,tag,"").Trim();
 foreach(Match m in Regex.Matches(s,tag)){
 int stamp=(int.Parse(m.Groups[1].Value)*60+int.Parse(m.Groups[2].Value))*1000+int.Parse(m.Groups[3].Value.PadRight(3,'0'))-offset;
 rows[stamp]=line;
 }}
 if(rows.Count==0)throw new InvalidDataException("没有找到时间标签，请使用带时间的 LRC 文件。");
 }
 public string At(double ms){
 int lo=0,hi=rows.Count;while(lo<hi){int mid=(lo+hi)/2;if(rows.Keys[mid]<=ms)lo=mid+1;else hi=mid;}return lo==0?"":rows.Values[lo-1];
 }
}
partial class Island{
 Timer levelsTick=new Timer{Interval=95},bt=new Timer{Interval=3000},motion=new Timer{Interval=20};
 Levels levels=new Levels();int previousVol=-2,volume;float progress;
 Stopwatch watch=new Stopwatch();string notice="",deviceName="";int charge=-1;bool radioBusy;
 Dictionary<string,Dictionary<string,Radio>> seen=new Dictionary<string,Dictionary<string,Radio>>();
 Lines lyrics;string forKey="";bool manual;double anchor;double rate=1;Stopwatch clock=new Stopwatch();
 ToolStripMenuItem lyricState;
 void InitializePlus(){InitMax();
 ContextMenuStrip.Items.Add(new ToolStripSeparator());
 ContextMenuStrip.Items.Add("载入本地歌词 (.lrc)…",null,delegate{LoadLyric();});
 lyricState=new ToolStripMenuItem("从头计时"){Enabled=false};ContextMenuStrip.Items.Add(lyricState);
 lyricState.Click+=delegate{if(!manual){manual=true;shift=0;anchor=0;clock.Restart();}else if(clock.IsRunning)clock.Stop();else clock.Start();UpdateMenu();};
 ContextMenuStrip.Items.Add("歌词从头开始",null,delegate{if(lyrics!=null){manual=true;shift=0;anchor=0;clock.Restart();UpdateMenu();}});
 ContextMenuStrip.Items.Add("歌词提前 0.5 秒",null,delegate{shift+=500;Invalidate();});
 ContextMenuStrip.Items.Add("歌词延后 0.5 秒",null,delegate{shift-=500;Invalidate();});
 ContextMenuStrip.Items.Add("关闭歌词",null,delegate{ClearLyric();});
 levelsTick.Tick+=delegate{int v=cfg.Volume?levels.Read():-2;if(v>=-1&&previousVol>=-1&&v!=previousVol)ShowVolume(v);previousVol=v;if(lyrics!=null)Invalidate();};
 bt.Tick+=delegate{Scan();};
 motion.Tick+=delegate{if(watch.ElapsedMilliseconds>Duration){notice="";motion.Stop();}progress+=(Math.Max(0,volume)/100f-progress)*.32f;Invalidate();};
 VisibleChanged+=delegate{UpdateTimers();if(Visible){previousVol=cfg.Volume?levels.Read():-2;if(cfg.Bluetooth)Scan();}else{motion.Stop();notice="";seen.Clear();}};
 Disposed+=delegate{levelsTick.Dispose();bt.Dispose();motion.Dispose();levels.Dispose();};
 }
 void UpdateMenu(){UpdateTimers();lyricState.Enabled=lyrics!=null;lyricState.Text=!manual?"改为手动计时":clock.IsRunning?"暂停歌词计时":"继续歌词计时";}
 void ClearLyric(){lastLine="";lyrics=null;manual=false;clock.Reset();UpdateMenu();Invalidate();}
 void LoadLyric(){if(!cfg.Music){MessageBox.Show("请先在设置中开启音乐信息与音波。");return;}
 using(var d=new OpenFileDialog{Filter="LRC 歌词|*.lrc",Title="选择当前歌曲的本地歌词"}){
 if(d.ShowDialog(this)!=DialogResult.OK)return;
 try{
 if(new FileInfo(d.FileName).Length>2097152)throw new InvalidDataException("歌词文件超过 2 MB。");
 string text;try{text=File.ReadAllText(d.FileName,new System.Text.UTF8Encoding(false,true));}catch(System.Text.DecoderFallbackException){text=File.ReadAllText(d.FileName,System.Text.Encoding.GetEncoding(936));}
 lyrics=new Lines(text);shift=0;forKey=key;manual=!timeline||key=="";if(manual){anchor=0;clock.Restart();}
 UpdateMenu();Invalidate();
 if(manual)MessageBox.Show(this,"播放器未提供进度。点击确定后从零开始计时，可在状态胶囊右键菜单暂停或重新开始。","歌词计时");if(manual)clock.Restart();
 }catch(Exception ex){MessageBox.Show(this,ex.Message,"无法载入歌词");}
 }}
 bool timeline;
 void Sync(Now item){
 timeline=item.hasTime;
 if(lyrics!=null&&forKey!=""&&item.id!=""&&item.id!=forKey)ClearLyric();
 if(manual)return;
 if(!timeline){clock.Stop();return;}
 anchor=item.position;rate=item.speed;clock.Reset();if(item.playing)clock.Start();
 }
 int shift;string lastLine="";Stopwatch lyricMotion=new Stopwatch();string Line(){return lyrics==null?"":lyrics.At(shift+anchor+clock.Elapsed.TotalMilliseconds*(manual?1:rate));}
 int Duration{get{return notice=="vol"?1450:2850;}}
 void ShowVolume(int v){if(notice!="vol")progress=Math.Max(0,previousVol)/100f;volume=v;notice="vol";watch.Restart();motion.Start();}
 void ShowDevice(Radio r,bool connected){deviceName=r.name;charge=connected?r.battery:-1;notice=connected?"已连接":"已断开";watch.Restart();motion.Start();}
 async void Scan(){
 if(radioBusy||!cfg.Bluetooth)return;radioBusy=true;int revision=generation;
 try{foreach(string kind in new[]{"BluetoothDevice","BluetoothLEDevice"}){
 try{
 var map=await Task.Run(()=>Radio.Connected(kind));if(IsDisposed||!Visible||revision!=generation)return;
 Dictionary<string,Radio> old;if(seen.TryGetValue(kind,out old)){
 foreach(var p in old)if(!map.ContainsKey(p.Key))ShowDevice(p.Value,false);
 foreach(var p in map)if(!old.ContainsKey(p.Key))ShowDevice(p.Value,true);
 }
 seen[kind]=map;if(kind=="BluetoothDevice")TrackMax(map.Values.ToArray());
 }catch{}
 }}finally{radioBusy=false;}
 }
 bool Banner(Graphics g){
 float h=compact;
 if(notice!=""){
 float ms=watch.ElapsedMilliseconds;float f=Math.Max(0,Math.Min(1,Math.Min(ms/170,(Duration-ms)/200)));float slide=h*(1-f)*(1-f);
 var state=g.Save();g.SetClip(new Rectangle(0,0,Width,compact));g.TranslateTransform(0,-slide);
 if(IsMax(deviceName)&&notice!="vol"){DrawMax(g,h);}else if(notice=="vol"){
 UI.Icon(g,volume<=0?0xe74f:volume<45?0xe993:0xe995,8,0,h,h*.45f,0xffffff);
 float x=h*1.3f,w=Width-h*3f;UI.Fill(g,0x34343b,x,h*.435f,w,h*.13f,h*.065f);
 if(progress>.01)UI.Fill(g,0xf7f7fb,x,h*.435f,w*progress,h*.13f,Math.Min(w*progress/2,h*.065f));
 Shine(g,volume<0?"静音":volume+"%",Width-h*1.65f,0,h*1.45f,h,h*.32f,0xffffff,true,true);
 }else{
 UI.Fill(g,notice=="已连接"?0x1178fa:0x44444c,12,h*.14f,h*.72f,h*.72f,h*.36f);
 UI.Icon(g,0xe702,12,h*.14f,h*.72f,h*.43f,0xffffff);
 Shine(g,deviceName,h*1.2f,0,Width-h*4.5f,h,h*.31f,0xffffff,true);
 Shine(g,notice+(charge<0?"":"  "+charge+"%"),Width-h*3.2f,0,h*2.95f,h,h*.29f,charge<0?0xcacbd2:0x77edb4,true,true);
 }
 g.Restore(state);return true;
 }
 string line=Line();if(line!=lastLine){lastLine=line;lyricMotion.Restart();}if(line.Length==0)return false;
 float rise=(float)Math.Pow(Math.Max(0,1-lyricMotion.Elapsed.TotalMilliseconds/250),2)*h*.24f;
 UI.Icon(g,0xe8d6,7,0,h,h*.41f,tint);
 float width=Width-h*1.65f;
 float size=Math.Max(.245f*h,Math.Min(h*.36f,width/Math.Max(1,line.Length+1)));
 if(line.Length>24){int mid=line.Length/2;Shine(g,line.Substring(0,mid),h*1.05f,rise,width,h*.49f,size,0xffffff,true,true);Shine(g,line.Substring(mid),h*1.05f,rise+h*.46f,width,h*.49f,size,0xffffff,true,true);}else Shine(g,line,h*1.05f,rise,width,h,size,0xffffff,true,true);return true;
 }
}
