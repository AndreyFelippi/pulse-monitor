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
    p=new Preferences(); var a=new AlertState(); var r=new Reading { RamLoad=89,CpuTemp=79,GpuTemp=79,Hotspot=99 };
    a.Update(r,p); Check(a.Cpu==AlertLevel.Normal && a.Gpu==AlertLevel.Normal && a.Ram==AlertLevel.Normal,"Below warning thresholds stays neutral");
    r.RamLoad=90; r.CpuTemp=r.GpuTemp=80; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Warning && a.Gpu==AlertLevel.Warning && a.Ram==AlertLevel.Warning,"Exact 80 C and 90 percent thresholds turn yellow");
    r.RamLoad=94; r.CpuTemp=r.GpuTemp=84; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Warning && a.Gpu==AlertLevel.Warning && a.Ram==AlertLevel.Warning,"Below red stays yellow");
    r.RamLoad=95; r.CpuTemp=r.GpuTemp=85; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Critical && a.Gpu==AlertLevel.Critical && a.Ram==AlertLevel.Critical,"Exact 85 C and 95 percent thresholds turn red");
    r.RamLoad=94; r.CpuTemp=r.GpuTemp=84; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Critical && a.Gpu==AlertLevel.Critical && a.Ram==AlertLevel.Critical,"Red hysteresis avoids flicker");
    r.RamLoad=92; r.CpuTemp=r.GpuTemp=82; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Warning && a.Gpu==AlertLevel.Warning && a.Ram==AlertLevel.Warning,"Red drops back to yellow");
    r.RamLoad=89; r.CpuTemp=r.GpuTemp=79; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Warning && a.Gpu==AlertLevel.Warning && a.Ram==AlertLevel.Warning,"Yellow hysteresis avoids flicker");
    r.RamLoad=87; r.CpuTemp=r.GpuTemp=77; a.Update(r,p);
    Check(a.Cpu==AlertLevel.Normal && a.Gpu==AlertLevel.Normal && a.Ram==AlertLevel.Normal,"Yellow drops back to normal");
    r.Hotspot=100; r.GpuTemp=84; a.Update(r,p); Check(a.Gpu==AlertLevel.Critical && a.GpuCore==AlertLevel.Warning,"Hotspot independently overrides core warning");
    r.Hotspot=97; a.Update(r,p); Check(a.Gpu==AlertLevel.Warning,"Cooled hotspot does not keep a yellow core red");
    r.Hotspot=null; r.GpuTemp=85; a.Update(r,p); Check(a.Gpu==AlertLevel.Critical,"Core works without hotspot");
    r.GpuTemp=null; r.CpuTemp=null; a.Update(r,p); Check(a.Gpu==AlertLevel.Normal && a.Cpu==AlertLevel.Normal,"Missing sensors clear stale warnings");
    r.GpuTemp=95; r.RamLoad=100; p.Alerts=false; a.Update(r,p);
    Check(a.Gpu==AlertLevel.Normal && a.Cpu==AlertLevel.Normal && a.Ram==AlertLevel.Normal,"Disable alerts clears all colors");
    Check(Style.AlertColor(AlertLevel.Warning,Color.White)==Color.FromArgb(213,188,123) && Style.AlertColor(AlertLevel.Critical,Color.White)==Color.FromArgb(211,137,137),"Colors match approved preview");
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
