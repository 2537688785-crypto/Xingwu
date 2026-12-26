using System;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

partial class Box
{
    Preferences options;
    string SettingsFile { get { return Path.Combine(Path.GetDirectoryName(path),"settings-v7.xml"); } }
    bool settingsOpen,invalidFile;
    Label shortcutHint;
    void ReadSettings()
    {
        try{options=testing?new Preferences():Preferences.Load(SettingsFile);}
        catch{options=new Preferences();invalidFile=true;}
    }

    void PreferencesDialog(int tab)
    {
        if(settingsOpen||busy)return;
        settingsOpen=true;
        history.Hide();
        try{
            using(var dialog=new SettingsWindow(options,z,tab,CommitSettings,testing)){
                dialog.TopMost=true;
                if(Visible)dialog.ShowDialog(this);
                else {dialog.StartPosition=FormStartPosition.CenterScreen;dialog.ShowDialog();}
            }
        }finally{settingsOpen=false;}
    }
    string CommitSettings(Preferences value,bool login)
    {
        if(testing)return null;
        bool changed=false,old=false;
        try {
            try{old=Login.Enabled();changed=old!=login;}catch{if(login)throw;}
            if(changed)Login.Change(login);
            value.Save(SettingsFile);
        }catch(Exception e){
            if(changed)try{Login.Change(old);}catch{return "保存失败，请检查 Windows 登录启动项。";}
            return "无法保存设置，"+e.Message;
        }
        var previousOptions=options;
        options=value;
        Skin.night=options.Dark();
        ApplySkin();
        if(previousOptions.Keys!=options.Keys)BindKeys();
        bool purge=previousOptions.Clipboard!=options.Clipboard||previousOptions.Pictures!=options.Pictures||
            previousOptions.Filter!=options.Filter||previousOptions.Skip!=options.Skip;
        ConfigureHistory(purge);
        island.Configure(options,previousOptions.ScreenIndex!=options.ScreenIndex);
        if(options.Island)island.Show();else island.Hide();
        SetIslandText();
        Info("设置已保存   ·   "+Summary());
        return null;
    }
    void SetIslandText(){islandButton.Text=island.Visible?"状态胶囊   ·   隐藏":"状态胶囊   ·   显示";}
    string Summary(){
        string state=!options.Clipboard?"剪贴板记录已关闭":history.DiskError?"剪贴板存储异常":history.paused?"剪贴板已暂停":options.Days>0?"剪贴板加密保留 "+options.Days+" 天":"剪贴板仅存内存";
        return state+"   ·   "+(registered&&clipKey&&snipKey?"全局快捷键已启用":"部分热键仅在窗口内生效");
    }
    void ConfigureHistory(bool purge)
    {
        pending.Stop();poll.Stop();
        if(watching){RemoveClipboardFormatListener(Handle);watching=false;}
        history.Configure(options,purge);
        if(!options.Clipboard)return;
        previous=GetClipboardSequenceNumber();
        watching=AddClipboardFormatListener(Handle);
        poll.Interval=watching?2000:(options.Eco?600:350);
        poll.Start();
    }
    void BindKeys()
    {
        if(registered)UnregisterHotKey(Handle,41);
        if(clipKey)UnregisterHotKey(Handle,42);
        if(snipKey)UnregisterHotKey(Handle,43);
        registered=RegisterHotKey(Handle,41,0x4003,options.Keys[0]);
        clipKey=RegisterHotKey(Handle,42,0x4003,options.Keys[1]);
        snipKey=RegisterHotKey(Handle,43,0x4003,options.Keys[2]);
        shortcutHint.Text=(registered?"":"窗口内  ")+"Ctrl + Alt + "+options.Keys[0];
        clipButton.Text="剪贴板 "+(clipKey?"":"窗口内 ") +options.Keys[1];
        snipButton.Text="截图贴图 "+(snipKey?"":"窗口内 ")+options.Keys[2];
    }
    void OnSystemTheme(object sender,UserPreferenceChangedEventArgs e)
    {
        if(IsDisposed||!IsHandleCreated||options.Theme!=2)return;
        try{BeginInvoke((Action)delegate{if(!IsDisposed){Skin.night=options.Dark();ApplySkin();}});}catch(InvalidOperationException){}
    }
    void StartServices()
    {
        BindKeys();ConfigureHistory(true);history.BeginStorage(Path.GetDirectoryName(path));
        island.Configure(options,true);
        if(options.Island)island.Show();
        SetIslandText();
        tray.ContextMenuStrip.Items.Insert(1,new ToolStripMenuItem("设置",null,delegate{PreferencesDialog(0);}));
        try{SystemEvents.UserPreferenceChanged+=OnSystemTheme;}catch{}
        if(!note.ReadOnly)Info(invalidFile?"设置文件异常，已使用默认值。剪贴板记录已关闭。":Summary());
        if(options.Hidden&&!invalidFile&&!note.ReadOnly)Hide();
    }
}

partial class History
{
    Preferences config=new Preferences();
    Button pauseButton;
    public void Configure(Preferences cfg,bool clear)
    {
        if(clear){ClearAll();if(!cfg.Clipboard)paused=false;}
        config=cfg;
        while(Count>cfg.Limit)Remove(Count-1);
        pauseButton.Text=paused?"继续记录":"暂停记录";
        AdjustStorage(clear);
        msg.Text=paused?"记录已暂停":"双击或回车复制，再按 Ctrl + V 粘贴";
    }
}

partial class Island
{
    Preferences cfg=new Preferences();
    int generation;
    public void Configure(Preferences next,bool reposition)
    {
        if(cfg.SourceMode!=next.SourceMode||!next.Music)ResetPlayer();
        cfg=next;generation++;
        Opacity=cfg.Alpha/100.0;
        if(reposition){
            var monitors=Screen.AllScreens;
            var screen=cfg.ScreenIndex>0&&cfg.ScreenIndex<=monitors.Length?monitors[cfg.ScreenIndex-1]:Screen.PrimaryScreen;
            var area=screen.WorkingArea;
            Location=new System.Drawing.Point(area.Left+(area.Width-Width)/2,area.Top+6);
        }
        if(!cfg.Bluetooth){StopMax();seen.Clear();notice="";}
        batteryMenu.Enabled=cfg.Bluetooth;
        if(!cfg.Music){
            playing=live=false;track=artist=key="";ClearLyric();timeline=false;
            if(art!=null){art.Dispose();art=null;}
            output.Dispose();
        }
        if(!cfg.Volume){levels.Dispose();if(notice=="vol")notice="";}
        UpdateTimers();Invalidate();
    }
    void UpdateTimers()
    {
        pulse.Interval=cfg.Eco?3000:1500;
        bt.Interval=cfg.Eco?6500:3000;
        levelsTick.Interval=cfg.Eco?165:95;
        twinkle.Interval=cfg.Eco?80:40;twinkle.Enabled=Visible&&cfg.Stars==2;
        pulse.Enabled=Visible;
        barsTimer.Enabled=Visible&&cfg.Music;
        bt.Enabled=Visible&&cfg.Bluetooth;
        levelsTick.Enabled=Visible&&(cfg.Volume||lyrics!=null);
    }
}
