using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Threading.Tasks;
class SelectArea:Form{
 Bitmap shot;Point start;bool down;public Rectangle area;
 public SelectArea(Bitmap b,Rectangle r){
 shot=b;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;Bounds=r;TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;Cursor=Cursors.Cross;
 KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();};
 MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Right){Close();return;}start=e.Location;down=true;Capture=true;};
 MouseMove+=(s,e)=>{if(down){UpdateArea(e.Location);Invalidate();}};
 MouseUp+=(s,e)=>{if(!down)return;down=false;UpdateArea(e.Location);if(area.Width>3&&area.Height>3)DialogResult=DialogResult.OK;else Invalidate();};
 }
 public void UpdateArea(Point p){area=Rectangle.Intersect(ClientRectangle,Rectangle.FromLTRB(Math.Min(p.X,start.X),Math.Min(p.Y,start.Y),Math.Max(p.X,start.X),Math.Max(p.Y,start.Y)));}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.DrawImageUnscaled(shot,0,0);using(var shade=new SolidBrush(Color.FromArgb(105,0,0,0)))g.FillRectangle(shade,ClientRectangle);
 if(down){g.DrawImage(shot,area,area,GraphicsUnit.Pixel);using(var pen=new Pen(UI.C(0x9888ff),2))g.DrawRectangle(pen,area);}
 else TextRenderer.DrawText(g,"拖动框选贴图    ·    右键或 Esc 取消",SystemFonts.MenuFont,PointToClient(Cursor.Position)+new Size(14,18),Color.White,Color.Black);
 }
}
class Sticker:Form{
 Point anchor;
 public Sticker(Bitmap image,Rectangle r){
 FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;Bounds=r;TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;Cursor=Cursors.SizeAll;
 Paint+=(s,e)=>{e.Graphics.DrawImageUnscaled(image,0,0);e.Graphics.DrawRectangle(Pens.MediumSlateBlue,0,0,Width-1,Height-1);};
 MouseDown+=(s,e)=>anchor=e.Location;
 MouseMove+=(s,e)=>{if(e.Button==MouseButtons.Left)Location=MousePosition-new Size(anchor);};
 MouseDoubleClick+=(s,e)=>Close();KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();};
 ContextMenuStrip=new ContextMenuStrip();
 ContextMenuStrip.Items.Add("复制原图",null,delegate{try{Clipboard.SetImage(image);}catch(Exception e){MessageBox.Show(e.Message);}});
 ContextMenuStrip.Items.Add("另存为 PNG",null,delegate{using(var d=new SaveFileDialog{Filter="PNG|*.png",FileName="贴图-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")})if(d.ShowDialog()==DialogResult.OK)try{image.Save(d.FileName,System.Drawing.Imaging.ImageFormat.Png);}catch(Exception e){MessageBox.Show(e.Message);}});
 ContextMenuStrip.Items.Add("关闭贴图",null,delegate{Close();});
 FormClosed+=delegate{image.Dispose();ContextMenuStrip.Dispose();};
 }
}
