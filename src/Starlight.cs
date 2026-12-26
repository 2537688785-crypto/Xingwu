using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;

partial class Island
{
    readonly Timer twinkle=new Timer();
    readonly Stopwatch sky=Stopwatch.StartNew();
    double phaseStars;
#if TEST
    double demoPhase=-1;
#endif
    void SetupStars(){
        twinkle.Tick+=delegate{Invalidate(new Rectangle(0,0,Width,compact));};
        Disposed+=delegate{twinkle.Dispose();};
    }
    void StarFrame(){
        phaseStars=(sky.Elapsed.TotalSeconds%4.8)*Math.PI/2.4;
#if TEST
        if(demoPhase>=0)phaseStars=demoPhase;
#endif
    }
    void Shine(Graphics g,string s,float x,float y,float w,float h,float size,int color,bool bold=false,bool center=false){
        if(cfg.Stars==0||string.IsNullOrEmpty(s)){
            UI.Txt(g,s,x,y,w,h,size,color,bold,center);return;
        }
        var state=g.Save();
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using(var font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var fmt=new StringFormat{LineAlignment=StringAlignment.Center,Alignment=center?StringAlignment.Center:StringAlignment.Near,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter}){
            var rect=new RectangleF(x,y,w,h);
            bool neutral=color==0xffffff||color==0xdfecff;
            Color baseColor=neutral?UI.C(0xdcdcff):UI.C(color);
            Color halo=neutral?UI.C(0x9284ff):UI.C(color);
            bool moving=cfg.Stars==2;
            bool spectrum=moving&&(neutral||color==0x95ead9);
            float period=Math.Max(100f,Width*.56f);
            float origin=(float)(phaseStars/(2*Math.PI))*period;
            if(!moving){period=Math.Max(1,Math.Min(w,g.MeasureString(s,font).Width));origin=center?x+(w-period)/2:x;}
            using(var fill=new LinearGradientBrush(new PointF(origin,0),new PointF(origin+period,0),baseColor,Color.White))
            using(var glow=new LinearGradientBrush(new PointF(origin,0),new PointF(origin+period,0),halo,halo)){
                if(moving){
                    float[] stops={0f,.16f,.34f,.45f,.51f,.565f,.70f,.85f,1f};
                    Color[] colors=spectrum?new[]{
                        UI.C(0xaf95ff),UI.C(0xd1a6ff),UI.C(0x82baff),UI.C(0x64efff),
                        Color.White,UI.C(0xd8ffff),UI.C(0x70f3e3),UI.C(0x82bfff),UI.C(0xaf95ff)
                    }:new[]{baseColor,baseColor,baseColor,Lighten(baseColor,.25f),Color.White,
                        Lighten(baseColor,.35f),baseColor,baseColor,baseColor};
                    fill.InterpolationColors=new ColorBlend{Positions=stops,Colors=colors};
                    var soft=new Color[colors.Length];
                    for(int j=0;j<soft.Length;j++)soft[j]=Color.FromArgb(j==4?21:9,colors[j]);
                    glow.InterpolationColors=new ColorBlend{Positions=stops,Colors=soft};
                }else{
                    fill.InterpolationColors=new ColorBlend{Positions=new[]{0f,.5f,1f},Colors=new[]{baseColor,Color.White,baseColor}};
                    glow.LinearColors=new[]{Color.FromArgb(7,halo),Color.FromArgb(7,halo)};
                }
                for(int j=0;j<8;j++){
                    float r=size*.115f;
                    var offset=rect;
                    offset.Offset(r*(float)Math.Cos(j*Math.PI/4),r*(float)Math.Sin(j*Math.PI/4));
                    g.DrawString(s,font,glow,offset,fmt);
                }
                g.DrawString(s,font,fill,rect,fmt);
            }
        }
        g.Restore(state);
    }
    static Color Lighten(Color c,float a){
        return Color.FromArgb(c.R+(int)((255-c.R)*a),c.G+(int)((255-c.G)*a),c.B+(int)((255-c.B)*a));
    }
}
