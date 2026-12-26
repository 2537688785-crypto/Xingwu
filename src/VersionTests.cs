#if TEST
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
partial class Box
{
    void CheckVersion()
    {
        try{History.VerifyStore();}catch(Exception ex){Console.WriteLine(ex.ToString());Environment.Exit(10);}MakeLogo();var p=new Preferences();
        if(p.Clipboard||p.Pictures||!p.Filter||!p.Eco)throw new Exception("defaults");
        if(!ClipGuard.BlockText("483 701",p)||ClipGuard.BlockText("下午喝咖啡",p)||
           !ClipGuard.SkipSource("KeePassXC",p.Skip)||!ClipGuard.SkipSource("EXAMPLE","example.exe"))throw new Exception("privacy");
        p.Keys="JJS";if(p.Valid())throw new Exception("keys");
        p.Keys="MNB";p.Limit=5;p.Save(SettingsFile);
        if(Preferences.Load(SettingsFile).Keys!="MNB")throw new Exception("persistence");
        p.Clipboard=true;history.Configure(p,true);
        for(int j=0;j<8;j++)history.Store("sample"+j,null);
        if(history.Count!=5)throw new Exception("limit");
        history.Configure(options,true);if(history.Count!=0)throw new Exception("purge");
        using(var w=new SettingsWindow(options,z,0,CommitSettings,true)){
            w.Opacity=0;w.Show();
            for(int n=0;n<6;n++){
                w.SelectPage(n);
                using(var bmp=new Bitmap(w.Width,w.Height)){
                    w.DrawToBitmap(bmp,w.ClientRectangle);bmp.Save("settings"+n+".png");
                }
            }
            w.Close();
        }
        File.WriteAllText(SettingsFile,"<invalid>");bool rejected=false;try{Preferences.Load(SettingsFile);}catch{rejected=true;}if(!rejected)throw new Exception("invalid XML");options.Save(SettingsFile);var restricted=new Preferences{Music=false,Bluetooth=false,Volume=false};
        using(var preview=new Island(()=>{},()=>{},()=>{})){
            preview.Configure(restricted,true);preview.Opacity=0;preview.Show();preview.VerifyPower(false);
            preview.Hide();preview.VerifyPower(true);preview.TestModes();
        }
        Console.WriteLine("PASS power gates");
        Console.WriteLine("PASS preferences, privacy, limits, settings UI");
    }
}
partial class Island
{
    public void TestModes(){
        for(int k=0;k<=2;k++){
            cfg.Stars=k;Show();UpdateTimers();
            if(twinkle.Enabled!=(k==2))throw new Exception("twinkle");
            Hide();if(twinkle.Enabled)throw new Exception("hidden");
        }
        Console.WriteLine("PASS starlight modes and idle timer");
    }
    public void VerifyPower(bool hidden)
    {
        if(twinkle.Enabled==hidden||bt.Enabled||levelsTick.Enabled||barsTimer.Enabled||pulse.Enabled==hidden)throw new Exception("timer state");
        if(pulse.Interval!=3000)throw new Exception("eco cadence");
    }
}
#endif
