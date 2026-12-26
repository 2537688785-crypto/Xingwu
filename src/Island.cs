using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class Island:Form{
 [DllImport("kernel32.dll")]static extern bool GetSystemTimes(out long idle,out long kernel,out long user);
 [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
 long idle,total,rx=-1,stamp;
 Timer pulse=new Timer{Interval=1500};
 string cpu="CPU —",net="↓ —",track="";
 object manager;bool waiting;Point down;bool moved;
 public Island(Action open,Action clips,Action snap){
 FormBorderStyle=FormBorderStyle.None;TopMost=true;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;DoubleBuffered=true;
 Font=new Font("Microsoft YaHei UI",9,FontStyle.Bold);BackColor=Color.FromArgb(0,0,0);
 var a=Screen.PrimaryScreen.WorkingArea;int h=Font.Height+30;
 ClientSize=new Size(Math.Min(a.Width,Font.Height*21),h);Location=new Point(a.Left+(a.Width-Width)/2,a.Top+6);
 using(var path=new System.Drawing.Drawing2D.GraphicsPath()){path.AddArc(0,0,h,h,90,180);path.AddArc(Width-h,0,h,h,270,180);path.CloseFigure();Region=new Region(path);}
 Cursor=Cursors.Hand;
 MouseDown+=(s,e)=>{down=e.Location;moved=false;};
 MouseMove+=(s,e)=>{if(e.Button==MouseButtons.Left&&(moved||Math.Abs(e.X-down.X)+Math.Abs(e.Y-down.Y)>4)){moved=true;Location=MousePosition-new Size(down);}};
 SetupStars();Motion(open,clips,snap);InitWave();
 ContextMenuStrip=new ContextMenuStrip();
 ContextMenuStrip.Items.Add("上一首",null,delegate{Media(177);});ContextMenuStrip.Items.Add("播放 / 暂停",null,delegate{Media(179);});ContextMenuStrip.Items.Add("下一首",null,delegate{Media(176);});
 ContextMenuStrip.Items.Add("打开星坞",null,delegate{open();});
 InitializePlus();pulse.Tick+=delegate{RefreshStats();};
 VisibleChanged+=delegate{UpdateTimers();if(Visible)RefreshStats();};
 Disposed+=delegate{pulse.Dispose();};
 }
 protected override bool ShowWithoutActivation{get{return true;}}
 void Media(byte code){keybd_event(code,0,0,UIntPtr.Zero);keybd_event(code,0,2,UIntPtr.Zero);}
 public void RefreshStats(){
 long i,k,u;if(GetSystemTimes(out i,out k,out u)){if(total!=0&&k+u>total)cpu="CPU "+Math.Max(0,100-(i-idle)*100/(k+u-total))+"%";total=k+u;idle=i;}
 try{
 long now=DateTime.UtcNow.Ticks;
 long bytes=NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up&&n.NetworkInterfaceType!=NetworkInterfaceType.Loopback&&n.NetworkInterfaceType!=NetworkInterfaceType.Tunnel).Sum(n=>n.GetIPStatistics().BytesReceived);
 if(rx>=0&&now>stamp){double v=Math.Max(0,bytes-rx)*1e7/(now-stamp)/1024;net="↓ "+(v>=1024?(v/1024).ToString("0.0")+" MB/s":v.ToString("0")+" KB/s");}
 rx=bytes;stamp=now;
 }catch{net="↓ —";}
 Invalidate();if(cfg.Music)Song();
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;StarFrame();Deck(g);if(Banner(g))return;if(live||playing){Player(g);return;}int x=Font.Height;
 Draw(g,DateTime.Now.ToString("HH:mm"),x/2,x*4,UI.C(0x95ead9));
 Draw(g,cfg.SourceMode!=2||string.IsNullOrEmpty(track)?"星坞":track,x*4,Width-x*17,Color.White);
 Draw(g,net,Width-x*13,x*6,UI.C(0x95ead9));
 Draw(g,cpu,Width-x*7,x*4,Color.White);
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;UI.Fill(g,0x24242a,Width-compact+3,5,compact-10,compact-10,(compact-10)/2f);Draw(g,"▶",Width-compact+5,compact-12,Color.White);
 }
 void Draw(Graphics g,string t,int l,int w,Color c){if(cfg.Stars!=0&&t!="▶"){Shine(g,t,l,0,w,compact,Font.SizeInPoints*g.DpiY/72f,c.ToArgb()&0xffffff,true,true);return;}TextRenderer.DrawText(g,t,Font,new Rectangle(l,0,w,compact),c,TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);}
}
