using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
partial class Island{
 ToolStripMenuItem batteryMenu;
 bool maxConnected,lowShown,requested;
 DateTime nextCheck;
 Listener current;
 string lastStatus="等待连接";
 void InitMax(){
 sparkle.Tick+=delegate{if(!Fresh)sparkle.Stop();if(level>0)Invalidate();};
 Disposed+=delegate{sparkle.Dispose();};
 batteryMenu=new ToolStripMenuItem("检查耳机电量");
 ContextMenuStrip.Items.Insert(0,batteryMenu);
 ContextMenuStrip.Items.Insert(1,new ToolStripSeparator());
 ContextMenuStrip.Opening+=delegate{batteryMenu.Text="检查耳机电量   ·   "+lastStatus;};
 batteryMenu.Click+=delegate{
 if(!maxConnected){MaxBanner("未检测到连接");Scan();return;}
 if(Fresh&&!approx){MaxBanner(pctMax+"%");return;}if(current!=null){requested=true;MaxBanner("正在扫描");return;}
 CheckMax(true);
 };
 VisibleChanged+=delegate{if(!Visible)StopMax();};
 Disposed+=delegate{StopMax();};
 }
 void StopMax(){var old=current;current=null;if(old!=null)old.Dispose();pctMax=-1;plugged=false;sparkle.Stop();maxConnected=false;if(level>0&&!Disposing&&!IsDisposed)LayoutIsland(level);lowShown=false;lastStatus="等待连接";}
 void MaxBanner(string text){
 lastStatus=text;deviceName="AirPods Max 2";notice=text;charge=-1;watch.Restart();motion.Start();
 }
 static bool IsMax(string name){return name!=null&&name.IndexOf("AirPods Max",StringComparison.OrdinalIgnoreCase)>=0;}
 void TrackMax(Radio[] devices){
 var found=devices.Where(d=>IsMax(d.name)).ToArray();
 if(found.Length!=1){if(maxConnected)StopMax();lastStatus=found.Length==0?"未连接":"多个同名设备";return;}
 bool first=!maxConnected;maxConnected=true;
 if(first){if(level>0)LayoutIsland(level);MaxBanner("已连接");nextCheck=DateTime.MinValue;}
 if(pctMax>=0&&!Fresh){pctMax=-1;Invalidate();}if(found[0].battery>=0){if(current!=null){current.Dispose();current=null;}MaxReading(found[0].battery,false,false,first);return;}
 if(current==null&&DateTime.UtcNow>=nextCheck)CheckMax(false);
 }
 void MaxReading(int pct,bool charging,bool estimate,bool announce){
 announce=announce||!Fresh||plugged!=charging;received=DateTime.UtcNow;pctMax=pct;plugged=charging;approx=estimate;sparkle.Enabled=charging;Invalidate();bool low=!charging&&pct<=20;
 string msg=(charging?"充电中 ":low?"低电量 ":"")+(estimate?"约 ":"")+pct+"%";
 lastStatus=msg;if(announce||low&&!lowShown)MaxBanner(msg);
 lowShown=low;
 }
 public static int Decode(byte[] b){
 if(b.Length<27||b[0]!=7||b[1]!=25||b[3]!=0x2d||b[4]!=0x20)return -1;
 int a=b[6]&15,c=b[6]>>4;
 if(a>10&&a!=15||c>10&&c!=15||a!=c&&a!=15&&c!=15)return -1;
 int v=Math.Min(a,c);if(v>10)return -1;
 return v*10+((b[7]&0x30)!=0?128:0);
 }
 async void CheckMax(bool manualCheck){
 requested=manualCheck;var l=new Listener();current=l;lastStatus="正在扫描";if(requested)MaxBanner(lastStatus);
 int result=-1,hits=0;bool conflict=false;
 l.Report=(b,r)=>{if(r< -75)return;int v=Decode(b);if(v<0)return;lock(l){if(result!=-1&&result!=v)conflict=true;result=v;hits++;}};
 try{
 l.Start();
 for(int n=0;n<24;n++){await Task.Delay(500);if(current!=l||IsDisposed)return;if(l.Status=="Aborted")break;lock(l){if(hits>=3)break;}}
 int reading;lock(l)reading=hits>=2&&!conflict?result:-1;
 if(reading>=0)MaxReading(reading&127,(reading&128)!=0,true,requested||nextCheck==DateTime.MinValue);
 else{
 lastStatus=l.Status=="Aborted"?(l.error=="DisabledByUser"?"扫描受限":"扫描不可用"):conflict?"信号不一致":"未收到电量";
 if(requested||nextCheck==DateTime.MinValue)MaxBanner(lastStatus);
 }
 }catch{if(current==l){lastStatus="扫描不可用";if(requested)MaxBanner(lastStatus);}}
 finally{if(current==l){current=null;l.Dispose();nextCheck=DateTime.UtcNow.AddMinutes(lastStatus.StartsWith("扫描")?5:1);}}
 }
}
