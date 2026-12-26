using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class History:Form{
 public Action StateChanged;
 public bool paused;
 ListBox list=new ListBox{Dock=DockStyle.Fill,IntegralHeight=false,HorizontalScrollbar=true,BorderStyle=BorderStyle.None};
 class Item{
 public string file,text;public Bitmap pic;public DateTime created=DateTime.UtcNow;
 public override string ToString(){return pic!=null?"▧   图片   "+pic.Width+" × "+pic.Height:text.Substring(0,Math.Min(120,text.Length)).Replace("\r"," ").Replace("\n"," ");}
 }
 PictureBox preview=new PictureBox{Dock=DockStyle.Right,SizeMode=PictureBoxSizeMode.Zoom,Width=160};
 Label msg=new Label{Dock=DockStyle.Bottom,Height=35,Text="双击或回车复制，再按 Ctrl + V 粘贴"};
 public History(){
 Text="剪贴板  ·  最多 30 条  ·  退出星坞清空";Font=new Font("Microsoft YaHei UI",10);AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
 BackColor=UI.C(0xf4f5fb);ForeColor=UI.C(0x30344c);Padding=new Padding(16);msg.ForeColor=UI.C(0x696e89);msg.TextAlign=ContentAlignment.MiddleLeft;Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);ClientSize=new Size(680,410);StartPosition=FormStartPosition.CenterScreen;TopMost=true;KeyPreview=true;
 var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=Font.Height*2+13};
 Controls.AddRange(new Control[]{list,preview,msg,bar});
 foreach(string title in new[]{"复制","删除","清空历史","暂停记录"}){
 var b=new Tile{Text=title,scale=Font.Height/18f,bg=0xf4f5fb,Size=new Size(Font.Height*4,Font.Height+15)};bar.Controls.Add(b);if(title=="暂停记录")pauseButton=b;
 b.Click+=delegate{switch(title){case "复制":Copy();break;case "删除":Remove(list.SelectedIndex);break;case "清空历史":DiskError=false;ClearAll();PurgeDisk();Text=Caption;break;default:paused=!paused;b.Text=paused?"继续记录":"暂停记录";if(StateChanged!=null)StateChanged();msg.Text=paused?"记录已暂停":"正在记录文字和图片";break;}};
 }
 list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=Font.Height*2;list.DrawItem+=(s,e)=>{if(e.Index<0)return;bool on=(e.State&DrawItemState.Selected)!=0;using(var brush=new SolidBrush(UI.C(on?Skin.Pick(0xeeeaff,0x423765):Skin.panel)))e.Graphics.FillRectangle(brush,e.Bounds);var r=e.Bounds;r.X+=12;r.Width-=24;TextRenderer.DrawText(e.Graphics,list.Items[e.Index].ToString(),Font,r,UI.C(on?Skin.key:Skin.text),TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter);};list.SelectedIndexChanged+=delegate{var i=list.SelectedItem as Item;preview.Image=i==null?null:i.pic;};
 list.DoubleClick+=delegate{Copy();};
 KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Hide();if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Copy();}if(e.KeyCode==Keys.Delete)Remove(list.SelectedIndex);};
 FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
 }
 void Copy(){
 var i=list.SelectedItem as Item;if(i==null)return;
 try{if(i.pic!=null)Clipboard.SetImage(i.pic);else Clipboard.SetText(i.text);Hide();}catch{msg.Text="剪贴板忙，请重试";}
 }
 void Remove(int k,bool forget=true){if(k<0)return;var i=(Item)list.Items[k];list.Items.RemoveAt(k);if(forget)Erase(i.file);if(i.pic!=null)i.pic.Dispose();}
 void ClearAll(){while(list.Items.Count>0)Remove(0);}
 protected override void Dispose(bool d){if(d&&list!=null&&!list.IsDisposed){expiration.Dispose();while(Count>0)Remove(Count-1,false);}base.Dispose(d);}
 public int Count{get{return list.Items.Count;}}
 public void Store(string t,Bitmap b){
 if(t!=null){if(t.Length==0||t.Length>500000)return;for(int k=Count-1;k>=0;k--)if(((Item)list.Items[k]).text==t)Remove(k);}
 list.Items.Insert(0,new Item{text=t,pic=b});long bytes=0;
 for(int k=0;k<Count;k++){var p=((Item)list.Items[k]).pic;if(p!=null)bytes+=4L*p.Width*p.Height;if(k>=config.Limit||bytes>96000000){while(Count>k)Remove(k);break;}}
 if(Count>0){list.SelectedIndex=0;Persist((Item)list.Items[0]);}
 }
}
