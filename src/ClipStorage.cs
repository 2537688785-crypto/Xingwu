using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

partial class History
{
    string directory;
    readonly Timer expiration=new Timer{Interval=60000};

    bool Persistent { get {return directory!=null && config.Clipboard && config.Days>0;} }
    public bool DiskError {get;private set;}
    string Caption {get{return "剪贴板  ·  最多 "+config.Limit+" 条  ·  "+
        (DiskError?"历史文件读写异常":Persistent?"本机加密保留 "+config.Days+" 天":"退出星坞清空");}}
    void Fail(){
        DiskError=true;Text=Caption;
        msg.Text="历史文件读写异常，请检查本机目录权限和磁盘空间";
    }
    void Erase(string file){
        if(file==null)return;
        try{File.Delete(file);}catch{Fail();}
    }
    void PurgeDisk(){
        if(directory==null||!Directory.Exists(directory))return;
        try{foreach(string file in Directory.GetFiles(directory,"*.xclip"))Erase(file);}
        catch{Fail();}
    }
    static byte[] Encode(Item item){
        using(var stream=new MemoryStream())
        using(var w=new BinaryWriter(stream,Encoding.UTF8)){
            w.Write(item.created.Ticks);w.Write(item.pic!=null);w.Flush();
            if(item.pic==null)w.Write(item.text);
            else item.pic.Save(stream,ImageFormat.Png);
            w.Flush();
            return ProtectedData.Protect(stream.ToArray(),null,DataProtectionScope.CurrentUser);
        }
    }
    void Persist(Item item){
        if(!Persistent||item.file!=null)return;
        string file=null;
        try{
            Directory.CreateDirectory(directory);
            byte[] payload=Encode(item);
            file=Path.Combine(directory,item.created.Ticks.ToString("D19")+"-"+Guid.NewGuid().ToString("N")+".xclip");
            using(var f=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None))f.Write(payload,0,payload.Length);
            item.file=file;
        }catch{Erase(file);Fail();}
    }
    Item Decode(string file){
        if(new FileInfo(file).Length>60000000)throw new InvalidDataException();
        byte[] plain=ProtectedData.Unprotect(File.ReadAllBytes(file),null,DataProtectionScope.CurrentUser);
        using(var input=new MemoryStream(plain))
        using(var reader=new BinaryReader(input,Encoding.UTF8)){
            var item=new Item{file=file,created=new DateTime(reader.ReadInt64(),DateTimeKind.Utc)};
            if(item.created<=DateTime.UtcNow.AddDays(-config.Days))return null;
            if(reader.ReadBoolean()){
                if(!config.Pictures)return null;
                using(var png=new MemoryStream(plain,9,plain.Length-9,false))
                using(var image=Image.FromStream(png)){
                    if((long)image.Width*image.Height>12000000)return null;
                    item.pic=new Bitmap(image);
                }
            }else{
                item.text=reader.ReadString();
                if(ClipGuard.BlockText(item.text,config))return null;
            }
            return item;
        }
    }
    void Restore(){
        if(!Directory.Exists(directory))return;
        try{
            long size=0;
            foreach(string file in Directory.GetFiles(directory,"*.xclip").OrderByDescending(x=>x,StringComparer.Ordinal)){
                try{
                    if(Count>=config.Limit){Erase(file);continue;}
                    var entry=Decode(file);
                    if(entry==null){Erase(file);continue;}
                    if(entry.pic!=null){
                        size+=4L*entry.pic.Width*entry.pic.Height;
                        if(size>96000000){entry.pic.Dispose();Erase(file);continue;}
                    }
                    list.Items.Add(entry);
                }catch{Fail();}
            }
            if(Count>0)list.SelectedIndex=0;
        }catch{Fail();}
    }
    void Expire(){
        if(!Persistent)return;
        DateTime cutoff=DateTime.UtcNow.AddDays(-config.Days);
        for(int k=Count-1;k>=0;k--)if(((Item)list.Items[k]).created<=cutoff)Remove(k);
    }
    public void BeginStorage(string root){
        directory=Path.Combine(root,"ClipHistory");
        expiration.Tick+=delegate{Expire();};
        if(Persistent){Restore();expiration.Start();}
    }
    void AdjustStorage(bool clear){
        Text=Caption;
        if(directory==null)return;
        if(clear||!Persistent){
            PurgeDisk();
            foreach(Item i in list.Items)i.file=null;
        }
        if(Persistent){
            Expire();
            foreach(Item i in list.Items)Persist(i);
        }
        expiration.Enabled=Persistent;
    }
}
