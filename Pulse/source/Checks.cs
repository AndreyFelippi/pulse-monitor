using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace PulseApp {
 static class Checks {
  static int count;
  static void Check(bool condition,string name) { if(!condition) throw new Exception(name); count++; }
  [STAThread] static int Main(string[] args) {
   string dir=Path.Combine(Path.GetTempPath(),"Pulse-check-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
   try {
    string file=Path.Combine(dir,"preferences.txt");
    File.WriteAllLines(file,new[]{"taskbar-v1","-5","temperature"});
    var p=Preferences.Load(file); Check(p.Offset==-5 && p.CpuMode==0 && p.RamAlert==95 && p.StripWidth==208,"Migration preserves position and defaults");
    File.WriteAllLines(file,new[]{"taskbar-v1","-15","usage"});
    p=Preferences.Load(file); Check(p.CpuMode==1 && p.GpuMode==1 && p.Offset==-15,"Old usage setting migrates");
    p.RamMode=1; p.GpuMode=2; p.CpuAlert=88; p.Alerts=false; p.Save(file); p=Preferences.Load(file);
    Check(p.RamMode==1 && p.GpuMode==2 && p.CpuAlert==88 && !p.Alerts && p.Offset==-15 && p.StripWidth==158,"Settings survive restart");
    p.Save(file); Check(!File.Exists(file+".tmp"),"Atomic replace leaves no temporary preferences");
    File.WriteAllLines(file,new[]{"taskbar-v2","cpu=2","gpu=2","ram=2","ramAlert=999","cpuAlert=bad","offset=123"});
    p=Preferences.Load(file); Check(p.RamMode==0 && p.RamAlert==100 && p.CpuAlert==85 && p.Offset==0,"Invalid settings bounded; strip remains accessible");
    p=new Preferences(); var a=new AlertState(); var r=new Reading { RamLoad=94,CpuTemp=84,GpuTemp=84,Hotspot=99 };
    a.Update(r,p); Check(!a.Cpu && !a.Gpu && !a.Ram,"Below thresholds stays neutral");
    r.RamLoad=95; r.CpuTemp=85; a.Update(r,p); Check(a.Cpu && a.Ram && !a.Gpu,"Exact CPU and RAM thresholds activate");
    r.RamLoad=94; r.CpuTemp=84; a.Update(r,p); Check(a.Cpu && a.Ram,"Hysteresis avoids flickering at boundary");
    r.RamLoad=92; r.CpuTemp=82; a.Update(r,p); Check(!a.Cpu && !a.Ram,"Below return margin clears alert");
    r.Hotspot=100; a.Update(r,p); Check(a.Gpu,"Hotspot alone triggers GPU alert");
    r.Hotspot=null; r.GpuTemp=85; a.Update(r,p); Check(a.Gpu,"Core works without hotspot");
    r.GpuTemp=null; r.CpuTemp=null; a.Update(r,p); Check(!a.Gpu && !a.Cpu,"Missing sensors do not leave stale warnings");
    r.GpuTemp=95; r.RamLoad=100; p.Alerts=false; a.Update(r,p); Check(!a.Gpu && !a.Cpu && !a.Ram,"Disable alerts clears colors");
    if(args.Length>0) {
     Application.EnableVisualStyles(); Native.SetProcessDPIAware();
     using(var dialog=new SettingsDialog(new Preferences())) using(var image=new Bitmap(dialog.Width,dialog.Height)) {
      dialog.Show(); Application.DoEvents(); dialog.DrawToBitmap(image,new Rectangle(0,0,dialog.Width,dialog.Height)); image.Save(args[0]); dialog.Close();
     }
    }
    Console.WriteLine(count+" checks passed"); return 0;
   } catch(Exception e) { Console.Error.WriteLine(e); return 1; }
   finally { if(Path.GetFullPath(dir).StartsWith(Path.GetFullPath(Path.GetTempPath()),StringComparison.OrdinalIgnoreCase) && Path.GetFileName(dir).StartsWith("Pulse-check-")) Directory.Delete(dir,true); }
  }
 }
}
