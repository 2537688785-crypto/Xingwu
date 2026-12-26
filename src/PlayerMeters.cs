using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Linq;

[ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface SessionsManager {
    void GetAudioSessionControl();
    void GetSimpleAudioVolume();
    void GetSessionEnumerator(out SessionCollection items);
}
[ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface SessionCollection {
    void GetCount(out int count);
    void GetSession(int index,[MarshalAs(UnmanagedType.IUnknown)]out object session);
}
[ComImport,Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface SessionInfo {
    void GetState(out int state);
    void GetDisplayName();void SetDisplayName();void GetIconPath();void SetIconPath();
    void GetGroupingParam();void SetGroupingParam();void RegisterAudioSessionNotification();
    void UnregisterAudioSessionNotification();void GetSessionIdentifier();void GetSessionInstanceIdentifier();
    void GetProcessId(out int pid);
}

sealed class PlayerMeters : IDisposable {
    static readonly string[] names={"kugou","kgmusic","kgaudio","kgservice","qqmusic","cloudmusic",
        "spotify","applemusic","itunes","foobar2000","musicbee","aimp","zunemusic","酷狗音乐","网易云音乐"};
    public static bool Accept(string source,int mode){
        if(mode==2)return true;
        string id=(source??"").ToLowerInvariant();
        if(id.Contains("wallpaper")||id.Contains("kdesk")||id.Contains("lively")||id.Contains("壁纸"))return false;
        if(mode==1)return id.Contains("kugou")||id.Contains("kgmusic")||id.Contains("酷狗音乐")||id=="kgaudio"||id=="kgservice";
        return names.Any(n=>id.Contains(n));
    }
    readonly List<Meter> meters=new List<Meter>();
    DateTime next;
    public bool Available;
    static void Release(object o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
    public void Dispose(){
        foreach(var m in meters)Release(m);
        meters.Clear();next=DateTime.MinValue;Available=false;
    }
    void Refresh(int mode,bool eco){
        Dispose();next=DateTime.UtcNow.AddMilliseconds(eco?2000:1000);
        Enumerator devices=null;Endpoint endpoint=null;object service=null;SessionCollection sessions=null;
        try{
            devices=(Enumerator)new Devices();
            devices.GetDefaultAudioEndpoint(0,1,out endpoint);
            Guid iid=typeof(SessionsManager).GUID;
            endpoint.Activate(ref iid,23,IntPtr.Zero,out service);
            ((SessionsManager)service).GetSessionEnumerator(out sessions);
            int count;sessions.GetCount(out count);Available=true;
            for(int i=0;i<count;i++){
                object session=null;
                try{
                    sessions.GetSession(i,out session);
                    var info=(SessionInfo)session;
                    int pid,state;info.GetState(out state);if(state!=1)continue;
                    info.GetProcessId(out pid);if(pid<=0)continue;
                    using(var process=Process.GetProcessById(pid)){
                        if(!Accept(process.ProcessName,mode))continue;
                    }
                    var m=(Meter)session;
                    meters.Add(m);session=null;
                }catch{}finally{Release(session);}
            }
        }catch{Available=false;}
        finally{Release(sessions);Release(service);Release(endpoint);Release(devices);}
    }
    public float Sample(int mode,bool eco){
        if(DateTime.UtcNow>=next)Refresh(mode,eco);
        float value=0;
        foreach(var m in meters)try{float v;m.GetPeakValue(out v);value=Math.Max(value,v);}catch{}
        return value;
    }
}
partial class Island {
    readonly PlayerMeters players=new PlayerMeters();
    void ResetPlayer(){
        players.Dispose();output.Dispose();lastPeak=DateTime.MinValue;
        live=playing=false;track=artist=key="";retry=DateTime.MinValue;
        if(art!=null){art.Dispose();art=null;}
        tint=0x73efd3;
        if(!manual&&lyrics!=null)ClearLyric();
    }
}
