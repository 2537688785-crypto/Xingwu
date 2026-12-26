using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Island{
 int pctMax=-1;bool plugged,approx;
 DateTime received;
 Timer sparkle=new Timer{Interval=70};
 bool Fresh{get{return maxConnected&&pctMax>=0&&(DateTime.UtcNow-received).TotalSeconds<150;}}
 int Tone{get{return plugged?0x50efa7:pctMax<=20?0xff855e:0x82c1ff;}}
 string Percent{get{return (approx?"≈":"")+pctMax+"%";}}
 void PaintHeadset(Graphics g,float x,float y,float d){
 var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(d/100,d/100);
 using(var p=new Pen(UI.C(0x49719f),7))g.DrawArc(p,13,8,74,87,163,214);
 using(var p=new Pen(UI.C(0x92c7fb),4))g.DrawArc(p,13,6,74,87,193,155);
 using(var p=new Pen(UI.C(0x5683b2),6))g.DrawArc(p,17,13,66,76,213,114);
 for(int j=0;j<2;j++){
 var cup=g.Save();g.TranslateTransform(j==0?20:80,68);g.RotateTransform(j==0?-9:9);
 UI.Fill(g,0x33547e,j==0?-6:-19,-20,25,45,10);
 UI.Fill(g,0x99c6ee,j==0?-2:-13,-16,15,36,7);
 if(j==1)UI.Fill(g,0x91b3df,-5,-29,13,6,3);
 Skin.Gradient(g,0xc4e3ff,0x4275ad,-15,-23,28,48,12);
 UI.Fill(g,0x93bfe7,-10,-17,10,32,5);g.Restore(cup);}
 g.Restore(state);
 }
 void Gauge(Graphics g,float x,float y,float d,float amount){
 using(var p=new Pen(UI.C(0x29303b),d*.096f)){
 g.DrawEllipse(p,x,y,d,d);p.Color=UI.C(Tone);p.StartCap=p.EndCap=LineCap.Round;
 if(pctMax>0)g.DrawArc(p,x,y,d,d,-90,3.6f*pctMax*amount);}
 if(plugged){
 float glow=(float)(.5+.5*Math.Sin(Environment.TickCount*.006));
 using(var b=new SolidBrush(Color.FromArgb(160+(int)(glow*95),UI.C(0x65ffb8))))
 g.FillPolygon(b,new[]{new PointF(x+.58f*d,y+.15f*d),new PointF(x+.28f*d,y+.55f*d),new PointF(x+.47f*d,y+.55f*d),new PointF(x+.4f*d,y+.86f*d),new PointF(x+.73f*d,y+.45f*d),new PointF(x+.53f*d,y+.45f*d)});
 }else PaintHeadset(g,x+.15f*d,y+.15f*d,d*.7f);
 }
 void DrawMax(Graphics g,float h){
 bool display=Fresh&&notice.Contains("%");
 float f=Math.Min(1,watch.ElapsedMilliseconds/440f);
 float size=h*(.64f+.16f*(float)Math.Sin(f*2.5));
 PaintHeadset(g,h*.25f,(h-size)/2,size);
 Shine(g,"AirPods Max 2",h*1.22f,0,Width-h*4.65f,h,h*.32f,0xffffff,true);
 Shine(g,notice,Width-h*3.61f,0,h*(display?2.48f:3.4f),h,h*.27f,display?Tone:0xb7d8ff,true,true);
 if(display)Gauge(g,Width-h*.96f,h*.19f,h*.62f,1-(float)Math.Pow(1-f,3));
 }
 void BatteryRow(Graphics g,float h){
 float y=h*2.43f;
 UI.Fill(g,over==5?0x203149:0x101923,11,y,Width-22,h*.94f,h*.38f);
 PaintHeadset(g,h*.48f,y+h*.13f,h*.68f);
 Shine(g,"AirPods Max 2",h*1.35f,y,Width-h*4.65f,h*.94f,h*.282f,0xdfecff,true);
 if(Fresh){
 Shine(g,Percent,Width-h*3.1f,y,h*1.68f,h*.94f,h*.31f,Tone,true,true);
 Gauge(g,Width-h*1.21f,y+h*.17f,h*.6f,1);
 }else Shine(g,lastStatus.Contains("%")?"等待更新":lastStatus,Width-h*3.6f,y,h*3.25f,h*.94f,h*.255f,0xb2c6e2,false,true);
 }
}
