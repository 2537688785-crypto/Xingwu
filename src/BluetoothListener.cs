using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Runtime.InteropServices.WindowsRuntime;
class Listener:IDisposable{
 object watcher,token;EventInfo ev;Type t;public int count,apple,pods;
 public Action<byte[],short> Report;
 public string Status{get{return watcher==null?"none":P(watcher,"Status").ToString();}}
 static object P(object o,string k){return o.GetType().GetProperty(k).GetValue(o,null);}
 public string error="";public void Stopped(object s,object e){error=P(e,"Error").ToString();}
 public void Start(){
 t=Type.GetType("Windows.Devices.Bluetooth.Advertisement.BluetoothLEAdvertisementWatcher, Windows.Devices.Bluetooth, ContentType=WindowsRuntime",true);
 watcher=Activator.CreateInstance(t);
 ev=t.GetEvent("Received");var callback=Delegate.CreateDelegate(ev.EventHandlerType,this,GetType().GetMethod("OnPacket"));
 var stop=t.GetEvent("Stopped");stop.GetAddMethod().Invoke(watcher,new object[]{Delegate.CreateDelegate(stop.EventHandlerType,this,GetType().GetMethod("Stopped"))});token=ev.GetAddMethod().Invoke(watcher,new object[]{callback});t.GetMethod("Start").Invoke(watcher,null);
 }
 public void OnPacket(object sender,object e){
 try{
 Interlocked.Increment(ref count);
 var ad=P(e,"Advertisement");
 foreach(object m in (System.Collections.IEnumerable)P(ad,"ManufacturerData")){
 if((ushort)P(m,"CompanyId")!=76)continue;
 Interlocked.Increment(ref apple);
 var buf=P(m,"Data");
 var bytes=(byte[])typeof(WindowsRuntimeBufferExtensions).GetMethods().Single(x=>x.Name=="ToArray"&&x.GetParameters().Length==1).Invoke(null,new[]{buf});
 if(bytes.Length<10||bytes[0]!=7)continue;
 Interlocked.Increment(ref pods);
 if(Report!=null)Report(bytes,(short)P(e,"RawSignalStrengthInDBm"));
 }
 }catch{error="PacketError";}
 }
 public void Dispose(){if(watcher==null)return;try{t.GetMethod("Stop").Invoke(watcher,null);if(token!=null)ev.GetRemoveMethod().Invoke(watcher,new[]{token});}catch{}watcher=null;}
}
