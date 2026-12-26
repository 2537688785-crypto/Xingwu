#if TEST
using System;
using System.IO;
using System.Drawing;
using System.Linq;
partial class History
{
    public static void VerifyStore(){
        string root=Path.Combine(Environment.CurrentDirectory,"test-"+Guid.NewGuid().ToString("N"));
        var p=new Preferences{Clipboard=true,Pictures=true,Days=7};
        using(var h=new History()){
            h.Configure(p,true);h.BeginStorage(root);
            h.Store("测试文字 hello",null);
            var pic=new Bitmap(24,32);pic.SetPixel(4,1,Color.Red);h.Store(null,pic);
            h.Store("delete me",null);h.Remove(0);
            var old=new Item{created=DateTime.UtcNow.AddDays(-8),text="expired"};
            h.Persist(old);
            if(h.DiskError||!File.Exists(old.file))throw new Exception("DPAPI write failed");
        }
        using(var h=new History()){
            h.Configure(p,true);h.BeginStorage(root);
            if(h.Count!=2||h.DiskError||((Item)h.list.Items[0]).pic.GetPixel(4,1).R!=255||((Item)h.list.Items[1]).text!="测试文字 hello")throw new Exception("history restore "+h.Count);
            if(Directory.GetFiles(h.directory).Length!=2)throw new Exception("expired");
            var q=p.Copy();q.Days=0;h.Configure(q,false);
            if(Directory.GetFiles(h.directory).Length!=0||h.Count!=2)throw new Exception("disable");
            h.Configure(p,false);
            if(Directory.GetFiles(h.directory).Length!=2)throw new Exception("reenable");
            h.ClearAll();
            if(Directory.GetFiles(h.directory).Length!=0)throw new Exception("clear");
            Directory.Delete(h.directory);Directory.Delete(root);
        }
        Console.WriteLine("PASS DPAPI text + PNG, restart, delete, expiration, opt out, clear");
    }
}
#endif
