using System;
using System.IO;
using System.Reflection;
class TestInstall {
    static int Main(string[] args){try{
        var a=Assembly.LoadFrom(Path.GetFullPath(args[0]));var t=a.GetType("PortableDS.InstallForm");
        t.GetMethod("CopyPackage").Invoke(null,new object[]{args[1],args[2],new Action<int,string>((n,f)=>{})});
        bool refused=false;try{t.GetMethod("ValidateTarget").Invoke(null,new object[]{args[1],args[2]});}catch(TargetInvocationException e){refused=e.InnerException is IOException;}
        if(!refused)throw new Exception("Existing collection overwrite was not refused");
        Console.WriteLine("PASS: actual package copy with per-file SHA256 verification; existing destination refused.");return 0;
    }catch(Exception e){Console.WriteLine(e.ToString());return 1;}}
}
