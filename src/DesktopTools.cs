using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class Box {
 [DllImport("user32.dll")] static extern bool AddClipboardFormatListener(IntPtr h);
 [DllImport("user32.dll")] static extern bool RemoveClipboardFormatListener(IntPtr h);
 [DllImport("user32.dll")] static extern uint GetClipboardSequenceNumber();
 History history=new History();
 Island island;
 Button islandButton,clipButton,snipButton;
 bool watching,clipKey,snipKey,busy;
 Timer pending=new Timer{Interval=140};
 uint previous; Timer poll=new Timer{Interval=450};
 void Setup(){
 island=new Island(Reveal,ShowHistory,Snip);
 history.StateChanged=delegate{pending.Stop();previous=GetClipboardSequenceNumber();Info(Summary());};
 islandButton=ActionButton("状态胶囊   ·   隐藏",24,74,234,SwitchIsland,true);
 clipButton=ActionButton("剪贴板    Ctrl + Alt + V",273,74,234,ShowHistory,true);
 snipButton=ActionButton("截图贴图    Ctrl + Alt + S",522,74,234,Snip,true);
 if(testing)return;
 KeyDown+=(s,e)=>{if(e.Control&&e.Alt&&!settingsOpen){if((int)e.KeyCode==options.Keys[2]&&!snipKey){e.SuppressKeyPress=true;Snip();}if((int)e.KeyCode==options.Keys[1]&&!clipKey){e.SuppressKeyPress=true;ShowHistory();}if((int)e.KeyCode==options.Keys[0]&&!registered){e.SuppressKeyPress=true;Hide();}}};
 pending.Tick+=delegate{ReadNewItem();};
 poll.Tick+=delegate{ScheduleRead();};
 Shown+=delegate{
 tray.ContextMenuStrip.Items.Insert(1,new ToolStripMenuItem("剪贴板历史",null,delegate{ShowHistory();}));
 tray.ContextMenuStrip.Items.Insert(2,new ToolStripMenuItem("截图贴图",null,delegate{Snip();}));
 tray.ContextMenuStrip.Items.Insert(3,new ToolStripMenuItem("显示 / 隐藏状态胶囊",null,delegate{SwitchIsland();}));
 };
 FormClosed+=delegate{
 if(watching)RemoveClipboardFormatListener(Handle);
 if(clipKey)UnregisterHotKey(Handle,42);if(snipKey)UnregisterHotKey(Handle,43);
 poll.Dispose();pending.Dispose();history.Dispose();island.Dispose();
 };
 }
 void SwitchIsland(){
 if(busy||settingsOpen)return;
 if(island.Visible)island.Hide();else island.Show();
 options.Island=island.Visible;SetIslandText();
 try{options.Save(SettingsFile);}catch{Info("未能保存状态胶囊状态");}
 }
 void ShowHistory(){if(busy||settingsOpen)return;if(!options.Clipboard){PreferencesDialog(3);return;}if(history.Visible&&ActiveForm==history)history.Hide();else{history.Show();history.Activate();}}
 protected override void WndProc(ref Message m){
 if(m.Msg==0x31D && watching && options.Clipboard)ScheduleRead();
 if(m.Msg==0x312&&!busy&&!settingsOpen){switch(m.WParam.ToInt32()){case 41:Toggle();break;case 42:ShowHistory();break;case 43:Snip();break;}}
 base.WndProc(ref m);
 }
 async void Snip(){
 if(busy||settingsOpen)return;busy=true;bool main=Visible&&WindowState!=FormWindowState.Minimized,show=island.Visible;
 if(main)Hide();history.Hide();island.Hide();
 try{
 await Task.Delay(240);if(IsDisposed)return;
 var r=SystemInformation.VirtualScreen;
 using(var screen=new Bitmap(r.Width,r.Height)){
 using(var g=Graphics.FromImage(screen))g.CopyFromScreen(r.Location,Point.Empty,r.Size);
 using(var select=new SelectArea(screen,r)){
 if(select.ShowDialog()==DialogResult.OK){
 var rect=select.area;var crop=screen.Clone(rect,screen.PixelFormat);rect.Offset(r.Location);
 new Sticker(crop,rect).Show();main=false;
 }}}
 }catch(Exception e){MessageBox.Show(e.Message,"截图未完成");}
 finally{busy=false;if(!IsDisposed){if(show)island.Show();if(main)Reveal();}}
 }
}
