using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Threading.Tasks;
#if TEST
partial class Box {
 void CheckExtras(){
 for(int i=0;i<40;i++)history.Store(i.ToString(),null);
 history.Store("38",null);if(history.Count!=30)throw new Exception();
 history.Store(null,new Bitmap(40,40));
 using(var shot=new Bitmap(200,100))using(var sel=new SelectArea(shot,new Rectangle(0,0,200,100))){
 sel.UpdateArea(new Point(80,50));var check=sel.area;if(check.Width!=80)throw new Exception();}
 foreach(var key in new Keys[]{Keys.V,Keys.S,Keys.J}){
 bool ok=RegisterHotKey(Handle,45,0x4003,(uint)key);System.IO.File.AppendAllText("keys.txt",key+" "+ok+" "+Marshal.GetLastWin32Error()+" ");if(ok)UnregisterHotKey(Handle,45);}
 using(var p=new Sticker(new Bitmap(120,80),new Rectangle(0,0,120,80))){p.Opacity=0;p.Show();p.Close();}
 if(AddClipboardFormatListener(Handle)){RemoveClipboardFormatListener(Handle);System.IO.File.AppendAllText("keys.txt"," listener OK");}history.ApplySkin();island.RefreshStats();
 foreach(var f in new Form[]{island,history}){f.Opacity=0;f.ShowInTaskbar=false;f.Show();if(f==island){island.Probe();int h=f.Height;foreach(float v in new float[]{.25f,.6f,1f,.5f,0f,1f})island.LayoutIsland(v);if(f.Height<=h)throw new Exception();}using(var bmp=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bmp,new Rectangle(Point.Empty,f.Size));bmp.Save(f.GetType().Name+".png");}f.Hide();}
 }
}
#endif
