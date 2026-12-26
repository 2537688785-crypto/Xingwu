using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO;

sealed class Switch : CheckBox
{
    public Switch() { Cursor=Cursors.Hand; DoubleBuffered=true; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics;
        g.Clear(Parent.BackColor);
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int h=Height;
        UI.Fill(g,Checked?0x7962f4:Skin.Pick(0xc0c4d2,0x50516a),0,0,Width,h,h/2f);
        float s=h*.74f;
        UI.Fill(g,0xffffff,(Checked?Width-h:0)+h*.13f,h*.13f,s,s,s/2);
        if(Focused&&ShowFocusCues) ControlPaint.DrawFocusRectangle(g,ClientRectangle);
    }
}
sealed class SettingsWindow : Form
{
    readonly float scale;
    readonly Preferences prefs;
    readonly Panel[] pages=new Panel[6];
    readonly Button[] tabs=new Button[6];
    readonly string[] titles={"常规与外观","状态胶囊","音乐与耳机","剪贴板隐私","快捷键","关于"};
    readonly int[] glyphs={0xe713,0xe7f4,0xe7f6,0xe72e,0xe765,0xe946};
    readonly Func<Preferences,bool,string> save;
    Panel page;
    Label warning;
    Switch startup;
    ComboBox[] letters=new ComboBox[3];
    int D(int n){return (int)Math.Round(n*scale);}
    T Put<T>(Control root,T c,int x,int y,int w,int h) where T:Control
    {
        c.SetBounds(D(x),D(y),D(w),D(h));root.Controls.Add(c);return c;
    }
    Label TextAt(Control parent,string text,int x,int y,int w,int h,int size,bool bold=false,bool dim=false)
    {
        return Put(parent,new Label{Text=text,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false,
            ForeColor=UI.C(dim?Skin.muted:Skin.text),Font=new Font("Microsoft YaHei UI",size*scale,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)},x,y,w,h);
    }
    Button Btn(Control p,string text,int x,int y,int w,int h,Action click)
    {
        var b=Put(p,new Button{Text=text,Cursor=Cursors.Hand,FlatStyle=FlatStyle.Flat,ForeColor=UI.C(Skin.text),
            BackColor=UI.C(Skin.Pick(0xe8eaf4,0x35374d))},x,y,w,h);
        b.FlatAppearance.BorderSize=0;
        b.Click+=delegate{click();};return b;
    }
    Switch Toggle(int y,string name,string hint,bool value,Action<bool> update)
    {
        TextAt(page,name,0,y,410,25,15,true);
        TextAt(page,hint,0,y+25,440,22,12,false,true);
        var s=Put(page,new Switch{Checked=value,AccessibleName=name},456,y+8,42,23);
        s.CheckedChanged+=delegate{update(s.Checked);};return s;
    }
    ComboBox Choice(int y,string name,string[] options,int index,Action<int> update)
    {
        TextAt(page,name,0,y,240,34,15,true);
        var box=Put(page,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,
            BackColor=UI.C(Skin.Pick(0xecedf8,0x35374d)),ForeColor=UI.C(Skin.text),AccessibleName=name},261,y+3,235,32);
        box.DrawMode=DrawMode.OwnerDrawFixed;
        box.ItemHeight=D(25);
        box.DrawItem+=(sender,e)=>{
            if(e.Index<0)return;
            bool selected=(e.State&DrawItemState.Selected)!=0;
            using(var brush=new SolidBrush(selected?UI.C(0x614cce):box.BackColor))
                e.Graphics.FillRectangle(brush,e.Bounds);
            var bounds=e.Bounds;bounds.X+=D(6);bounds.Width-=D(8);
            TextRenderer.DrawText(e.Graphics,options[e.Index],box.Font,bounds,
                selected?Color.White:box.ForeColor,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
        };
        box.Items.AddRange(options);box.SelectedIndex=index;
        box.SelectedIndexChanged+=delegate{update(box.SelectedIndex);};return box;
    }
    public void SelectPage(int n)
    {
        for(int i=0;i<tabs.Length;i++){
            tabs[i].BackColor=i==n?UI.C(Skin.Pick(0xe3deff,0x3d3561)):BackColor;
            tabs[i].ForeColor=UI.C(i==n?Skin.key:Skin.muted);
            pages[i].Visible=i==n;
        }
        page=pages[n];
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
    void BeginDrag(){ReleaseCapture();SendMessage(Handle,161,(IntPtr)2,IntPtr.Zero);}
    void Commit()
    {
        prefs.Keys=string.Concat(letters.Select(l=>l.Text.Substring(l.Text.Length-1)));
        if(!prefs.Valid()){warning.Text="三个快捷键不能重复。";SelectPage(4);return;}
        string error=save(prefs,startup.Checked);
        if(error!=null){warning.Text=error;return;}
        DialogResult=DialogResult.OK;
    }
    public SettingsWindow(Preferences source,float z,int first,Func<Preferences,bool,string> apply,bool test)
    {
        prefs=source.Copy();scale=z;save=apply;
        AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;DoubleBuffered=true;KeyPreview=true;
        Text="星坞设置";ClientSize=new Size(D(730),D(502));
        Font=new Font("Microsoft YaHei UI",14*z,GraphicsUnit.Pixel);
        BackColor=UI.C(Skin.Pick(0xf1f2fa,0x191a2b));ForeColor=UI.C(Skin.text);
        using(var path=UI.Round(0,0,Width,Height,D(20)))Region=new Region(path);
        TextAt(this,"设置",24,16,120,44,23,true);
        TextAt(this,"星坞   7.4.0",24,440,140,32,13,true,true);
        var root=Put(this,new Panel{BackColor=UI.C(Skin.panel)},170,0,560,502);
        for(int i=0;i<tabs.Length;i++){
            int k=i;
            var tab=Btn(this,"        "+titles[i],12,82+i*50,146,43,()=>SelectPage(k));
            tab.TextAlign=ContentAlignment.MiddleLeft;
            tab.Paint+=(s,e)=>UI.Icon(e.Graphics,glyphs[k],D(7),D(6),D(31),D(16),tab.ForeColor.ToArgb());
            tabs[i]=tab;
            pages[i]=Put(root,new Panel(),30,14,504,408);
            TextAt(pages[i],titles[i],0,0,450,50,21,true);
        }
        var close=Btn(root,"×",506,17,34,32,Close);close.AccessibleName="关闭设置";
        page=pages[0];
        bool login=false,available=true;
        try{login=!test&&Login.Enabled();}catch{available=false;}
        startup=Toggle(64,"登录 Windows 时启动",available?"仅为当前账户启用，移动程序后需重新设置。":"当前环境无法读取启动项。",login,v=>{});
        startup.Enabled=available;
        Toggle(133,"启动时收起主窗口","可从系统托盘打开星坞。",prefs.Hidden,v=>prefs.Hidden=v);
        Toggle(202,"后台节能","降低闲置刷新频率，延长设备检测间隔。",prefs.Eco,v=>prefs.Eco=v);
        Choice(279,"界面主题",new[]{"深色","浅色","跟随系统"},prefs.Theme,i=>prefs.Theme=i);
        TextAt(page,"主题和偏好将在保存后生效。",0,330,490,35,13,false,true);
        page=pages[1];
        Toggle(65,"显示状态胶囊","关闭后停止音乐、音量和蓝牙监测。",prefs.Island,v=>prefs.Island=v);
        Toggle(138,"音量提示","音量改变或静音时短暂显示。",prefs.Volume,v=>prefs.Volume=v);
        var monitors=new[]{"主显示器"}.Concat(Screen.AllScreens.Select((m,i)=>"屏幕 "+(i+1)+"   "+m.Bounds.Width+" × "+m.Bounds.Height)).ToArray();
        Choice(220,"显示位置",monitors,prefs.ScreenIndex<monitors.Length?prefs.ScreenIndex:0,i=>prefs.ScreenIndex=i);
        Choice(283,"不透明度",new[]{"100%","90%","80%","70%"},(100-prefs.Alpha)/10,i=>prefs.Alpha=100-10*i);
        Choice(343,"文字效果",new[]{"关闭","静态柔光","渐变流光"},prefs.Stars,i=>prefs.Stars=i);
        page=pages[2];
        Toggle(64,"音乐信息与音波","默认只识别常见音乐播放器，避免壁纸和提示音触发。",prefs.Music,v=>prefs.Music=v);
        Choice(132,"播放显示来源",new[]{"常用音乐播放器","仅酷狗音乐","所有系统声音（旧版）"},prefs.SourceMode,i=>prefs.SourceMode=i);
        Toggle(197,"蓝牙连接与耳机电量","查询蓝牙状态，为 AirPods Max 尝试被动扫描广播。",prefs.Bluetooth,v=>prefs.Bluetooth=v);
        TextAt(page,"AirPods Max 2",0,273,470,38,16,true);
        TextAt(page,"带 ≈ 的电量为估算值。附近有同型号耳机时，读数可能来自其他设备。右键状态胶囊可手动检查。",0,313,475,68,14,false,true);
        page=pages[3];
        Toggle(54,"记录剪贴板历史","更改记录开关或过滤规则会清空历史。",prefs.Clipboard,v=>prefs.Clipboard=v);
        Toggle(109,"记录图片","可能包含截图和私人信息。默认只保存文字。",prefs.Pictures,v=>prefs.Pictures=v);
        Toggle(164,"过滤常见敏感文字","跳过部分验证码、密码和密钥，仍可能漏判。",prefs.Filter,v=>prefs.Filter=v);
        int[] limits={5,10,15,20,25,30};
        Choice(219,"条数上限",limits.Select(x=>x+" 条").ToArray(),Array.IndexOf(limits,prefs.Limit),i=>prefs.Limit=limits[i]);
        int[] days={0,1,7,30};
        Choice(262,"退出后保留",new[]{"不保留，退出清空","本机加密  ·  1 天","本机加密  ·  7 天","本机加密  ·  30 天"},Array.IndexOf(days,prefs.Days),i=>prefs.Days=days[i]);
        TextAt(page,"排除应用",0,310,460,25,15,true);
        var skip=Put(page,new TextBox{Text=prefs.Skip,MaxLength=1024,BorderStyle=BorderStyle.FixedSingle,BackColor=BackColor,ForeColor=ForeColor},0,338,495,34);
        skip.TextChanged+=delegate{prefs.Skip=skip.Text.Trim();};
        TextAt(page,"填写进程名，用逗号分隔。列表非空时也跳过未知来源。",0,371,500,30,12,false,true);
        page=pages[4];
        for(int j=0;j<3;j++){

            letters[j]=Choice(72+j*71,new[]{"呼出主窗口","剪贴板历史","截图贴图"}[j],
                Enumerable.Range(65,26).Select(a=>"Ctrl + Alt + "+(char)a).ToArray(),prefs.Keys[j]-65,i=>{});
        }
        Btn(page,"恢复默认键位",0,300,132,36,delegate{for(int j=0;j<3;j++)letters[j].SelectedIndex="JVS"[j]-65;});
        TextAt(page,"全局注册失败时，可在主窗口内使用对应快捷键。",0,352,490,32,13,false,true);
        page=pages[5];
        TextAt(page,"星坞   /   7.4.0 Preview",0,75,495,50,23,true);
        TextAt(page,"本地桌面工具箱     ·     Windows x64",0,135,490,35,14,false,true);
        TextAt(page,"数据与隐私",0,210,490,35,16,true);
        TextAt(page,"便签和偏好存放在 %LOCALAPPDATA%\\PocketBox。便签以明文保存。程序不包含遥测，也不会联网检查更新。",0,254,478,85,14,false,true);
        warning=TextAt(root,"",28,430,293,58,12,false,true);
        Btn(root,"取消",325,440,87,38,Close);
        var ok=Btn(root,"保存设置",423,440,107,38,Commit);
        ok.BackColor=UI.C(0x6953df);ok.ForeColor=Color.White;
        KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();};
        MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left)BeginDrag();};
        foreach(var p in pages) p.Controls[0].MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left)BeginDrag();};
        SelectPage(first);
    }
}
