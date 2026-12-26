using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
static class Skin{
 public static bool night=true;
 public static int Pick(int day,int dark){return night?dark:day;}
 public static int panel{get{return Pick(0xfcfdff,0x242539);}}
 public static int text{get{return Pick(0x24243b,0xf2f3ff);}}
 public static int muted{get{return Pick(0x646888,0xb8bbd6);}}
 public static int key{get{return Pick(0x5e49da,0xbeb2ff);}}
 public static void Gradient(Graphics g,int a,int b,float x,float y,float w,float h,float r){
 using(var path=UI.Round(x,y,w,h,r))using(var fill=new LinearGradientBrush(new RectangleF(x-1,y-1,w+2,h+2),UI.C(a),UI.C(b),32f))using(var edge=new Pen(Color.FromArgb(night?35:145,255,255,255),1)){
 g.FillPath(fill,path);g.DrawPath(edge,path);}
 }
 public static void Back(Graphics g,Control c){
 var root=c.FindForm();if(root==null)return;
 using(var brush=new LinearGradientBrush(new Rectangle(c==root?0:-c.Left,c==root?0:-c.Top,root.Width,root.Height),Color.Black,Color.White,32f)){
 brush.InterpolationColors=new ColorBlend{Positions=new[]{0f,.35f,.67f,1f},Colors=(night?new[]{0x363054,0x191b30,0x151827,0x243e47}:new[]{0xe4dfff,0xf1f1ff,0xe9eefb,0xcff5ed}).Select(UI.C).ToArray()};
 g.FillRectangle(brush,c.ClientRectangle);}
 }
}
partial class Box{
 Tile theme;
 void StartSkin(){
 Skin.night=options.Dark();
 theme=(Tile)ActionButton("",413,21,96,delegate{
 Skin.night=!Skin.night;options.Theme=Skin.night?0:1;ApplySkin();
 try{options.Save(SettingsFile);}catch{Info("本次已切换，未能保存主题设置");}
 });
 ApplySkin();
 }
 void ApplySkin(){
 theme.Text=Skin.night?"浅色":"深色";theme.icon=Skin.night?0xe706:0xe708;
 foreach(Control c in Controls){
 if(c is Label){c.ForeColor=UI.C(Skin.muted);c.BackColor=c==empty||c==placeholder?UI.C(Skin.panel):Color.Transparent;}
 if(c==files||c==note){c.BackColor=UI.C(Skin.panel);c.ForeColor=UI.C(Skin.text);}
 }
 history.ApplySkin();Invalidate(true);
 }
}
partial class History{
 public void ApplySkin(){
 BackColor=UI.C(Skin.Pick(0xf1f2fa,0x191a2b));ForeColor=UI.C(Skin.text);msg.ForeColor=UI.C(Skin.muted);
 list.BackColor=preview.BackColor=UI.C(Skin.panel);list.ForeColor=UI.C(Skin.text);
 Invalidate(true);
 }
}
partial class Island{
 Timer glide=new Timer{Interval=15};
 int compact;float level;bool expanded;int over=-1;
 public void LayoutIsland(float p){
 level=p;Height=compact+(int)Math.Round(compact*1.52*p);
 using(var path=UI.Round(0,0,Width,Height,compact/2f))Region=new Region(path);
 Invalidate();
 }
 void Motion(Action open,Action clips,Action snap){
 compact=Height;ResizeRedraw=true;
 glide.Tick+=delegate{float end=expanded?1:0;float p=level+(end-level)*.29f;if(Math.Abs(end-p)<.013){p=end;glide.Stop();}LayoutIsland(p);};
 MouseEnter+=delegate{expanded=true;glide.Start();};
 MouseLeave+=delegate{over=-1;expanded=false;glide.Start();};
 MouseMove+=(s,e)=>{int next=e.Y<compact?-1:e.X*5/Width;if(next!=over){over=next;Invalidate();}};
 MouseUp+=(s,e)=>{
 if(moved||e.Button!=MouseButtons.Left)return;
 if(e.Y<compact){if(e.X>Width-compact*1.55)Media(179);else open();return;}
 if(level<.65)return;
 switch(e.X*5/Width){case 0:Media(177);break;case 1:Media(179);break;case 2:Media(176);break;case 3:clips();break;case 4:snap();break;}
 };
 VisibleChanged+=delegate{if(!Visible&&!Disposing&&!IsDisposed){glide.Stop();expanded=false;over=-1;LayoutIsland(0);}};
 Disposed+=delegate{glide.Dispose();};
 }
 void Deck(Graphics g){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 Skin.Gradient(g,0x080809,0x000000,0,0,Width-1,Height-1,compact/2f-1);
 if(level==0)return;
 float w=Width/5f,h=compact;
 using(var pen=new Pen(Color.FromArgb(43,210,202,255)))g.DrawLine(pen,16,h,Width-16,h);
 int[] codes={0xe892,playing?0xe769:0xe768,0xe893,0xe77f,0xe722};
 string[] labels={"上一首",playing?"暂停":"播放 / 暂停","下一首","剪贴板","截图贴图"};
 for(int j=0;j<5;j++){
 float x=j*w,y=h+4;
 if(j==over)UI.Fill(g,0x29292c,x+5,y,w-10,h*1.25f,10);
 UI.Icon(g,codes[j],x+w/2-h*.35f,y,h*.7f,h*.43f,j<3?0xffffff:0x7ce8cb);
 UI.Txt(g,labels[j],x,y+h*.63f,w,h*.5f,h*.28f,0xeaeafa,false,true);
 }
 }
}
