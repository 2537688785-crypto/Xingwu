using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

partial class Box
{
    int retries;
    void ScheduleRead()
    {
        uint now=GetClipboardSequenceNumber();
        if(previous==now)return;
        previous=now;pending.Stop();
        if(history.paused||!options.Clipboard)return;
        retries=0;pending.Interval=35;pending.Start();
    }
    void ReadNewItem()
    {
        pending.Stop();
        if(history.paused||!options.Clipboard)return;
        if(previous!=GetClipboardSequenceNumber()){ScheduleRead();return;}
        if(!history.Read(previous)&&retries<3){
            pending.Interval=75<<retries;
            retries++;
            pending.Start();
        }
    }
}
partial class History
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern uint GetClipboardSequenceNumber();
    static bool Allowed(IDataObject data)
    {
        if(data.GetDataPresent("ExcludeClipboardContentFromMonitorProcessing")||
           data.GetDataPresent("Clipboard Viewer Ignore"))return false;
        const string flag="CanIncludeInClipboardHistory";
        if(!data.GetDataPresent(flag))return true;
        object raw=data.GetData(flag);
        var ms=raw as MemoryStream;
        var bytes=ms==null?raw as byte[]:ms.ToArray();
        return bytes!=null ? bytes.Length==4&&BitConverter.ToUInt32(bytes,0)==1 :
            (raw is int&&(int)raw==1)||(raw is uint&&(uint)raw==1);
    }
    public bool Read(uint seq)
    {
        try{
            if(!config.Clipboard||paused)return true;
            if(ClipGuard.BlockOwner(config)){msg.Text="已跳过排除的应用或无法确认的来源";return true;}
            var d=Clipboard.GetDataObject();
            if(d!=null)return Import(d,()=>seq==GetClipboardSequenceNumber()&&!paused&&config.Clipboard);
        }catch(Exception){ }
        msg.Text="剪贴板暂时不可读，仍未记录请重新复制";
        return false;
    }
    public bool Import(IDataObject d,Func<bool> unchanged)
    {
        if(!config.Clipboard||paused)return true;
        if(!Allowed(d)){msg.Text="来源应用不允许记录，已跳过";return true;}
        bool image=d.GetDataPresent(DataFormats.Bitmap);
        bool text=d.GetDataPresent(DataFormats.UnicodeText)||d.GetDataPresent(DataFormats.Text);
        if(text){
            string value=(d.GetData(DataFormats.UnicodeText) as string)??(d.GetData(DataFormats.Text) as string);
            if(value==null)return false;
            if(value.Length!=0){
                if(ClipGuard.BlockText(value,config)){msg.Text="已跳过敏感或过长的文字";return true;}
                if(unchanged()){Store(value,null);msg.Text="已记录文字   ·   双击复制，再按 Ctrl + V 粘贴";}
                return true;
            }
        }
        if(image){
            if(!config.Pictures){msg.Text="图片记录未启用";return true;}
            using(var p=d.GetData(DataFormats.Bitmap) as Image){
                if(p==null)return false;
                if(p.Width*(long)p.Height>12000000){msg.Text="图片超过 1200 万像素，已跳过";return true;}
                if(unchanged()){Store(null,new Bitmap(p));msg.Text="已记录图片   ·   双击复制，再按 Ctrl + V 粘贴";}
            }
        }else msg.Text="未找到可记录的文字或图片";
        return true;
    }
}
