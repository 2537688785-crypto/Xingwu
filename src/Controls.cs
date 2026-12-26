using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
class UI {
 public static Color C(int n){return Color.FromArgb(255,Color.FromArgb(n));}
 public static GraphicsPath Round(float x,float y,float w,float h,float r){
 var p=new GraphicsPath();float d=2*r;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;}
 public static void Fill(Graphics g,int c,float x,float y,float w,float h,float r){using(var p=Round(x,y,w,h,r))using(var b=new SolidBrush(C(c)))g.FillPath(b,p);}
 public static void Txt(Graphics g,string s,float x,float y,float w,float h,float size,int color,bool bold=false,bool center=false,string family="Microsoft YaHei UI"){
 using(var f=new Font(family,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 using(var b=new SolidBrush(C(color)))using(var fmt=new StringFormat{LineAlignment=StringAlignment.Center,Alignment=center?StringAlignment.Center:StringAlignment.Near,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})g.DrawString(s,f,b,new RectangleF(x,y,w,h),fmt);}
 public static void Icon(Graphics g,int code,float x,float y,float w,float size,int color){Txt(g,((char)code).ToString(),x,y,w,w,size,color,false,true,"Segoe MDL2 Assets");}
 public static void Logo(Graphics g,float x,float y){
 var st=g.Save();g.TranslateTransform(x,y);
 using(var p=Round(0,0,38,38,11))
 using(var b=new LinearGradientBrush(new Rectangle(0,0,38,38),C(0x9581ff),C(0x4137ce),65f))g.FillPath(b,p);
 using(var star=new GraphicsPath()){
 star.AddBezier(18,4,19.8f,12,21,13,29,15);
 star.AddBezier(29,15,21,17,19.8f,18,18,26);
 star.AddBezier(18,26,16,18,15,17,7,15);
 star.AddBezier(7,15,15,13,16,12,18,4);
 g.FillPath(Brushes.White,star);}
 using(var pen=new Pen(C(0x99f6eb),3.1f)){
 pen.StartCap=pen.EndCap=LineCap.Round;
 g.DrawBezier(pen,7,23,11,33,26,34,31,20);}
 g.FillEllipse(Brushes.White,26,6,3.7f,3.7f); g.Restore(st);}
}
class Tile:Button {
 public int type,icon; public float scale=1;
 public int bg=0xffffff;
 bool hover,down;
 public Tile(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;DoubleBuffered=true;UseVisualStyleBackColor=false;MouseEnter+=delegate{hover=true;Invalidate();};MouseLeave+=delegate{hover=down=false;Invalidate();};MouseDown+=delegate{down=true;Invalidate();};MouseUp+=delegate{down=false;Invalidate();};}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;if(bg==0xffffff)g.Clear(UI.C(Skin.panel));else if(Parent is Box)Skin.Back(g,this);else g.Clear(Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(scale,scale);
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;float w=Width/scale,h=Height/scale;
 if(type>0){
 int[] colors={0,0x6654e9,0xdff6ee,0xffebd9};
 int[] accents={0,0xffffff,0x126b57,0xa94e1e};
 int a=Skin.night?new[]{0,0xffffff,0x9af6d8,0xffca99}[type]:accents[type];
 int[] start=Skin.night?new[]{0,0x8264ff,0x19594f,0x694132}:new[]{0,0x8068ff,0xd1faeb,0xffefdc};int[] end=Skin.night?new[]{0,0x5134c5,0x143538,0x3f2b33}:new[]{0,0x5536ce,0xa4ead8,0xffc49e};
 Skin.Gradient(g,start[type],end[type],1,1,w-2,h-2,18);
 if(type==1){
 UI.Fill(g,0x8271f5,w-88,23,75,46,23);
 UI.Fill(g,0x292253,w-84,27,67,38,19);
 int[] bars={8,15,24,11,18,9};for(int i=0;i<6;i++)UI.Fill(g,i<3?0xbeb1ff:0x72efcb,w-72+i*8,46-bars[i]/2f,4,bars[i],2);
 }else{
 var st=g.Save();g.TranslateTransform(w-49,47);g.RotateTransform(11);
 if(type==2){
 UI.Fill(g,0x97dfc8,-28,-24,47,57,9);UI.Fill(g,0x21a885,-21,-28,46,57,9);UI.Fill(g,0xffffff,-16,-21,36,44,5);UI.Fill(g,0x14775f,-9,-32,22,11,4);
 for(int i=0;i<3;i++)UI.Fill(g,0x74cfb5,-10,-10+10*i,22-4*i,4,2);
 }else{
 UI.Fill(g,0xffbb86,-28,-22,52,49,9);UI.Fill(g,0xffffff,-24,-26,52,49,8);UI.Fill(g,0xff985e,-19,-21,42,39,5);
 UI.Fill(g,0xffe4a9,6,-16,10,10,5);
 using(var b=new SolidBrush(UI.C(0xc95835)))g.FillPolygon(b,new Point[]{new Point(-19,11),new Point(-7,-4),new Point(5,8),new Point(12,2),new Point(23,13),new Point(23,17),new Point(-19,17)});
 }g.Restore(st);}
 UI.Txt(g,type==1?"状态胶囊":type==2?"剪贴板":"截图贴图",16,15,145,31,19,a,true);
 UI.Txt(g,type==1?(Text.Contains("隐藏")?"已开启  ·  点击隐藏":"已隐藏  ·  点击开启"):(Text.Contains("窗口内")?"窗口内  ":"")+"Ctrl + Alt + "+Text.Substring(Text.Length-1),16,48,146,25,12,type==1?0xeae6ff:a);
 }else{
 bool strong=Text=="复制文件"||Text=="复制全文"||Text=="复制"||Text=="取消置顶";
 int c=strong?Skin.key:Skin.text;
 int baseColor=strong?Skin.Pick(0xe8e4ff,0x423765):bg==0xffffff?Skin.Pick(0xf0f1fa,0x303148):Skin.panel;Skin.Gradient(g,baseColor,baseColor,1,1,w-2,h-2,10);
 if(icon!=0)UI.Icon(g,icon,6,(h-30)/2,30,17,Skin.key);
 UI.Txt(g,Text,icon==0?0:31,0,w-(icon==0?0:35),h,13,c,strong,true);
 }
 if(hover||down||Focused&&ShowFocusCues)using(var p=UI.Round(0,0,w,h,type>0?18:10))using(var b=new SolidBrush(Color.FromArgb(down?54:26,Skin.night?Color.White:UI.C(0x4133a4))))g.FillPath(b,p);
 }
}
partial class Box{
 float z;
 int D(int n){return (int)Math.Round(z*n);}
 Label empty,placeholder;
 void UpdateEmpty(){if(empty!=null){files.Visible=files.Items.Count>0;empty.Visible=files.Items.Count==0;Invalidate();}}
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);var g=e.Graphics;Skin.Back(g,this);g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(z,z);
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;UI.Logo(g,24,19);UI.Txt(g,"星坞",72,16,100,42,22,Skin.text,true);
 for(int j=0;j<2;j++){
 int x=24+j*374;
 UI.Fill(g,Skin.Pick(0xdde0ed,0x141625),x,245,358,259,18);Skin.Gradient(g,Skin.panel,Skin.panel,x,243,358,259,18);
 UI.Icon(g,j==0?0xe838:0xe70f,x+12,255,32,19,Skin.key);
 UI.Txt(g,j==0?"文件中转":"随手记",x+47,253,140,35,16,Skin.text,true);
 UI.Txt(g,j==0?"支持多选":"自动保存",x+283,253,73,35,12,Skin.muted);
 using(var pen=new Pen(UI.C(Skin.Pick(0xe9eaf5,0x373950))))g.DrawLine(pen,x+18,295,x+340,295);
 }
 if(files!=null&&files.Items.Count==0)UI.Icon(g,0xe898,181,327,44,31,0x9991de);
 UI.Fill(g,0x39b891,28,522,7,7,3);
 }
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 void DragTop(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left){ReleaseCapture();SendMessage(Handle,161,(IntPtr)2,IntPtr.Zero);}}
 void Decorate(){
 empty=Add(new Label{Text="拖入文件或文件夹",BackColor=Color.White,ForeColor=UI.C(0x747a94),TextAlign=ContentAlignment.MiddleCenter},55,373,295,32);empty.BringToFront();files.Visible=false;
 placeholder=Add(new Label{Text="记下此刻的想法…",ForeColor=UI.C(0x858aa3),BackColor=Color.White},418,309,260,30);
 placeholder.Click+=delegate{note.Focus();};placeholder.BringToFront();
 EventHandler sync=delegate{placeholder.Visible=note.TextLength==0&&!note.Focused;};
 note.TextChanged+=sync;note.GotFocus+=sync;note.LostFocus+=sync;sync(null,null);
 MouseDown+=DragTop;
 using(var p=UI.Round(0,0,Width,Height,D(22)))Region=new Region(p);
 }
}


#if TEST
partial class Box{
 static void MakeLogo(){
 using(var f=new System.IO.BinaryWriter(System.IO.File.Create("box.ico"))){
 f.Write((short)0);f.Write((short)1);f.Write((short)1);
 f.Write((byte)128);f.Write((byte)128);f.Write((short)0);f.Write((short)1);f.Write((short)32);
 using(var b=new Bitmap(128,128))using(var g=Graphics.FromImage(b))using(var stream=new System.IO.MemoryStream()){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(128f/38,128f/38);UI.Logo(g,0,0);b.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
 f.Write((int)stream.Length);f.Write(22);f.Write(stream.ToArray());}}
 }
}
#endif
