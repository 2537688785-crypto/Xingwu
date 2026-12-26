using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Specialized;
partial class Box : Form {
 [DllImport("user32.dll",SetLastError=true)] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 static Color ink=Color.FromArgb(28,42,61),teal=Color.FromArgb(0,116,104),paper=Color.FromArgb(241,245,248);
 Label status;
 TextBox note;
 ListBox files;
 NotifyIcon tray;
 Timer delay=new Timer{Interval=600};
 bool dirty,registered,testing;
 string path;
 T Add<T>(T c,int x,int y,int w,int h) where T:Control {
 c.SetBounds(D(x),D(y),D(w),D(h));Controls.Add(c);return c;
 }
 Label Caption(string s,int x,int y,int w,int size,Color color){
 return Add(new Label{Text=s,Font=new Font("Microsoft YaHei UI",size,FontStyle.Bold),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft},x,y,w,36);
 }
 Button ActionButton(string s,int x,int y,int w,Action a,bool primary=false){

 int kind=s.StartsWith("状态胶囊")?1:s.StartsWith("剪贴板")?2:s.StartsWith("截图贴图")?3:0;
 int[] icons={0xe7f4,0xe8b7,0xe8ef,0xe70b,0xe790,0xe9d9};
 var b=Add(new Tile{Text=s,type=kind,scale=z,bg=y>=440?0xffffff:0xf4f5fb,icon=y==182?icons[(x-24)/124]:0},x,y,w,kind>0?92:y==182?42:34);
 b.FlatAppearance.BorderSize=0;
 b.Click+=delegate{try{a();}catch(Exception e){Info(e.Message);}};return b;
 }
 void Info(string s){status.Text=s;UpdateEmpty();}
 void Toggle(){if(Visible && WindowState!=FormWindowState.Minimized && Form.ActiveForm==this) Hide();else Reveal();}
 void Reveal(){Show();WindowState=FormWindowState.Normal;Activate();}

 void Save(){
 delay.Stop();if(!dirty)return;
 try{
 Directory.CreateDirectory(Path.GetDirectoryName(path));
 File.WriteAllText(path+".tmp",note.Text);
 if(File.Exists(path))File.Replace(path+".tmp",path,null);else File.Move(path+".tmp",path);
 dirty=false;Info("便签已保存到本机   ·   "+DateTime.Now.ToString("HH:mm:ss"));
 }catch(Exception e){Info("便签未保存   "+e.Message);}
 }
 void Collect(string[] paths){
 foreach(string p in paths)if(!files.Items.Cast<string>().Contains(p,StringComparer.OrdinalIgnoreCase))files.Items.Add(p);
 files.ClearSelected();Info("已收集 "+files.Items.Count+" 项   ·   未选中时复制全部，原文件留在原处");
 }
 string[] Pick(){
 var a=files.SelectedItems.Count>0?files.SelectedItems.Cast<string>():files.Items.Cast<string>();
 return a.ToArray();
 }
 void CopyFiles(){
 var items=Pick();if(items.Length==0){Info("请先拖入文件或文件夹");return;}
 if(items.Any(p=>!File.Exists(p)&&!Directory.Exists(p))){Info("有项目已移动或无法访问，请移出后重试");return;}
 var list=new StringCollection();list.AddRange(items);Clipboard.SetFileDropList(list);
 Info("已复制 "+items.Length+" 项   ·   在目标文件夹按 Ctrl + V 粘贴");
 }
 Box(bool test){
 testing=test;
 path=Path.Combine(test?Environment.CurrentDirectory:Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PocketBox","note.txt");

 ReadSettings();SuspendLayout();DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;
 using(var g=Graphics.FromHwnd(IntPtr.Zero))z=Math.Min(g.DpiX/96f,Math.Min((Screen.PrimaryScreen.WorkingArea.Height-12)/548f,(Screen.PrimaryScreen.WorkingArea.Width-12)/780f));
 paper=UI.C(0xf4f5fb);ink=UI.C(0x30344c);teal=UI.C(0x696e89);
 Font=new Font("Microsoft YaHei UI",14*z,GraphicsUnit.Pixel);Text="星坞 7.4.0 Preview";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 ClientSize=new Size(D(780),D(548));BackColor=paper;ForeColor=ink;FormBorderStyle=FormBorderStyle.None;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;KeyPreview=true;
 var hint=Add(new Label{Text="Ctrl + Alt + J",TextAlign=ContentAlignment.MiddleLeft,ForeColor=teal,Font=new Font(Font.FontFamily,12*z,GraphicsUnit.Pixel)},159,19,157,38);shortcutHint=hint;hint.MouseDown+=DragTop;
 var gear=(Tile)ActionButton("设置",317,21,86,delegate{PreferencesDialog(0);});gear.icon=0xe713;
 Button pin=null;pin=ActionButton("置顶",519,21,84,delegate{TopMost=!TopMost;pin.Text=TopMost?"取消置顶":"置顶";},true);
 ActionButton("收起",613,21,72,Hide);ActionButton("退出",695,21,61,Close);
 string[] names={"桌面","我的文档","计算器","记事本","画图","任务管理器"};
 string[] apps={"","","calc.exe","notepad.exe","mspaint.exe","Taskmgr.exe"};
 for(int i=0;i<6;i++){int j=i;ActionButton(names[j],24+124*i,182,112,delegate{
 if(j<2)Process.Start(new ProcessStartInfo(Environment.GetFolderPath(j==0?Environment.SpecialFolder.DesktopDirectory:Environment.SpecialFolder.MyDocuments)){UseShellExecute=true});
 else Process.Start(Path.Combine(Environment.SystemDirectory,apps[j]));
 });}


 files=Add(new ListBox{BorderStyle=BorderStyle.None,SelectionMode=SelectionMode.MultiExtended,HorizontalScrollbar=true,IntegralHeight=false},43,307,320,130);
 AllowDrop=true;DragEnter+=(s,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
 DragDrop+=(s,e)=>{var items=e.Data.GetData(DataFormats.FileDrop) as string[];if(items!=null)Collect(items);};
 ActionButton("复制文件",42,450,110,CopyFiles,true);
 ActionButton("移出选中",162,450,110,delegate{foreach(string p in files.SelectedItems.Cast<string>().ToArray())files.Items.Remove(p);Info("列表剩余 "+files.Items.Count+" 项");});
 ActionButton("清空",282,450,82,delegate{files.Items.Clear();Info("已清空列表，原文件保留");});
 note=Add(new TextBox{Multiline=true,BorderStyle=BorderStyle.None,ScrollBars=ScrollBars.None,MaxLength=0,AcceptsReturn=true},417,307,319,130);
 ActionButton("复制全文",416,450,156,delegate{if(note.Text.Length>0){Clipboard.SetText(note.Text);Info("已复制便签内容");}});
 ActionButton("插入时间",582,450,156,delegate{if(note.ReadOnly)return;note.SelectedText=DateTime.Now.ToString("yyyy-MM-dd HH:mm");note.Focus();});
 status=Add(new Label{Text="剪贴板记录默认关闭   ·   Esc 收起   ·   关闭主窗口退出",Font=new Font(Font.FontFamily,12*z,GraphicsUnit.Pixel),TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,ForeColor=teal},44,512,700,27);
 try{if(File.Exists(path))note.Text=File.ReadAllText(path);}catch(Exception e){note.ReadOnly=true;Info("读取失败，已锁定便签   "+e.Message);}
 note.TextChanged+=delegate{if(note.ReadOnly)return;dirty=true;delay.Stop();delay.Start();};delay.Tick+=delegate{Save();};
 KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;Hide();}};
 Setup();if(!testing){
 tray=new NotifyIcon{Icon=this.Icon,Text="星坞",Visible=true,ContextMenuStrip=new ContextMenuStrip()};
 tray.ContextMenuStrip.Items.Add("打开星坞",null,delegate{Reveal();});tray.ContextMenuStrip.Items.Add("退出",null,delegate{Close();});
 tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Reveal();};
 Shown+=delegate{StartServices();};
 }
 FormClosing+=(s,e)=>{Save();if(dirty && MessageBox.Show("保存失败，仍要退出并放弃更改吗？","星坞",MessageBoxButtons.YesNo)!=DialogResult.Yes){e.Cancel=true;Reveal();}};
 FormClosed+=delegate{if(!testing)try{Microsoft.Win32.SystemEvents.UserPreferenceChanged-=OnSystemTheme;}catch{}if(registered)UnregisterHotKey(Handle,41);if(tray!=null)tray.Dispose();};
 Decorate();StartSkin();ResumeLayout(true);
 }
 [STAThread] static int Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();
 #if TEST
 if(args.Contains("--test")){
 using(var b=new Box(true)){
 b.CheckReader();b.CheckVersion();b.CheckExtras();b.Collect(new[]{"A","B","A"});if(b.Pick().Length!=2)return 2;b.files.SelectedIndex=1;if(b.Pick().Single()!="B")return 3;
 b.note.Text="中文 test";b.Save();if(File.ReadAllText(b.path)!=b.note.Text)return 4;
 b.Opacity=0;b.ShowInTaskbar=false;b.Show();b.files.Items.Clear();b.UpdateEmpty();b.note.Clear();b.Info("剪贴板记录默认关闭   ·   Esc 收起   ·   关闭主窗口退出");using(var bmp=new Bitmap(b.Width,b.Height)){b.DrawToBitmap(bmp,new Rectangle(Point.Empty,b.Size));bmp.Save("Dark.png");Skin.night=false;b.ApplySkin();b.DrawToBitmap(bmp,new Rectangle(Point.Empty,b.Size));bmp.Save("Light.png");}
 }return 0;}
 #endif
 bool first;using(var mutex=new System.Threading.Mutex(true,"Local\\PocketBox_95217",out first)){
 if(!first){MessageBox.Show("星坞已在运行，请点击托盘图标或按 Ctrl + Alt + J。");return 0;}
 Application.Run(new Box(false));}return 0;
 }
}
