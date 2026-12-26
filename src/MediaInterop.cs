using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Threading.Tasks;
class Music {
 public static Type Manager=Type.GetType("Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager, Windows.Media.Control, ContentType=WindowsRuntime");
 public static object Run(Type t,object o,string name){
 var method=t.GetMethod(name);
 var op=method.Invoke(o,null);
 return Result(method,op);}
 public static object Result(System.Reflection.MethodInfo method,object op){
 var task=typeof(WindowsRuntimeSystemExtensions).GetMethods().Single(x=>x.Name=="AsTask"&&x.IsGenericMethod&&x.GetGenericArguments().Length==1&&x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType.Name=="IAsyncOperation`1").MakeGenericMethod(method.ReturnType.GetGenericArguments()).Invoke(null,new[]{op});
 return task.GetType().GetProperty("Result").GetValue(task,null);
 }
}
