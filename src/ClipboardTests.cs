#if TEST
using System;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
partial class Box
{
    void CheckReader()
    {
        var settings=new Preferences{Clipboard=true};
        history.Configure(settings,true);
        foreach(int value in new[]{0,1,2}){
            var d=new DataObject();
            d.SetData("CanIncludeInClipboardHistory",new MemoryStream(BitConverter.GetBytes(value)));
            d.SetData(DataFormats.UnicodeText,"正常文字"+value);
            history.Import(d,()=>true);
            if(history.Count!=(value==0?0:1))throw new Exception("flag");
        }
        var mixed=new DataObject();mixed.SetData(DataFormats.Bitmap,new Bitmap(15,15));
        mixed.SetData(DataFormats.UnicodeText,"复制的表格");
        history.Import(mixed,()=>true);
        history.Import(new DataObject("432109"),()=>true);
        history.Import(new DataObject("过期内容"),()=>false);
        if(history.Count!=2)throw new Exception("clipboard");
        settings.Pictures=true;history.Import(new DataObject(DataFormats.Bitmap,new Bitmap(8,8)),()=>true);
        if(history.Count!=3)throw new Exception("image");
        history.Configure(options,true);
        Console.WriteLine("PASS clipboard data formats and privacy");
    }
}
#endif
