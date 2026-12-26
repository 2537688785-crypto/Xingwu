using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Runtime.InteropServices;

public sealed class Preferences
{
    public bool Hidden, Clipboard, Pictures;
    public bool Eco=true, Island=true, Music=true, Bluetooth=true, Volume=true, Filter=true;
    public string Skip="1Password, KeePass, KeePassXC, Bitwarden, LastPass";
    public string Keys="JVS";
    public int SourceMode, Stars=2, Days, Theme, Limit=30, ScreenIndex, Alpha=100;

    public Preferences Copy() { return (Preferences)MemberwiseClone(); }
    public bool Valid()
    {
        return SourceMode>=0 && SourceMode<=2 && Stars>=0 && Stars<=2 && (Days==0||Days==1||Days==7||Days==30) && Keys!=null && Regex.IsMatch(Keys,"^[A-Z]{3}$") && Keys.Distinct().Count()==3
            && Theme>=0 && Theme<=2 && Limit>=5 && Limit<=30 && Limit%5==0 && Alpha>=70 && Alpha<=100 && Alpha%10==0
            && ScreenIndex>=0 && Skip!=null && Skip.Length<=1024;
    }
    public static Preferences Load(string file)
    {
        if(!File.Exists(file))
        {
            string old=Path.Combine(Path.GetDirectoryName(file),"appearance.txt");
            return new Preferences { Theme=File.Exists(old)&&File.ReadAllText(old)=="light"?1:0 };
        }
        using(var input=File.OpenRead(file))
        {
            var p=(Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(input);
            if(!p.Valid()) throw new InvalidDataException();
            return p;
        }
    }
    public void Save(string file)
    {
        if(!Valid()) throw new InvalidDataException("设置格式有误，请检查快捷键。");
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        using(var output=File.Create(file+".tmp")) new XmlSerializer(typeof(Preferences)).Serialize(output,this);
        if(File.Exists(file)) File.Replace(file+".tmp",file,null);
        else File.Move(file+".tmp",file);
    }
    public bool Dark()
    {
        if(Theme!=2) return Theme==0;
        try { return (int)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",0)==0; }
        catch { return true; }
    }
}

static class Login
{
    const string Key=@"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Entry="PocketBox7";
    static string Command { get { return "\""+Application.ExecutablePath+"\""; } }
    public static bool Enabled()
    {
        using(var key=Registry.CurrentUser.OpenSubKey(Key))
            return key!=null && string.Equals(key.GetValue(Entry) as string,Command,StringComparison.OrdinalIgnoreCase);
    }
    public static void Change(bool on)
    {
        using(var key=Registry.CurrentUser.CreateSubKey(Key))
        {
            if(on) key.SetValue(Entry,Command);
            else if(Enabled()) key.DeleteValue(Entry,false);
        }
    }
}

static class ClipGuard
{
    [DllImport("user32.dll")] static extern IntPtr GetClipboardOwner();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr window,out int pid);
    static readonly Regex Sensitive=new Regex(@"(?i)^(?:\d[ -]?){4,8}$|验证码|动态口令|密码[：:=]|verification code|one.time (?:pass|code)|\b(?:password|passwd|access[_-]?token|api[_-]?key|secret)\s*[=:]|\bbearer\s+\S+|-----BEGIN [A-Z ]*PRIVATE KEY|\b(?:ghp_|sk-|github_pat_)\S{12,}",RegexOptions.Compiled);
    public static bool BlockText(string s,Preferences prefs)
    {
        return s==null || s.Length>500000 || (prefs.Filter && Sensitive.IsMatch(s.Trim()));
    }
    public static bool SkipSource(string name,string skip)
    {
        return skip.Split(',', '，',';','；','\n').Any(s=> {
            string key=s.Trim();
            if(key.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)) key=key.Substring(0,key.Length-4);
            return key.Length>0 && key.Equals(name,StringComparison.OrdinalIgnoreCase);
        });
    }
    public static bool BlockOwner(Preferences p)
    {
        if(string.IsNullOrWhiteSpace(p.Skip)) return false;
        try
        {
            int pid;
            var h=GetClipboardOwner();
            if(h==IntPtr.Zero || GetWindowThreadProcessId(h,out pid)==0) return true;
            using(var process=Process.GetProcessById(pid)) return SkipSource(process.ProcessName,p.Skip);
        }
        catch { return true; }
    }
}
