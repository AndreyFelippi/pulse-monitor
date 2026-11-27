using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace PulseApp {
 static class Checks {
  static int count;
  static void Check(bool condition,string name) { if(!condition) throw new Exception(name); count++; }
  [STAThread] static int Main(string[] args) {
   if(args.Length>0 && args[0]=="--menu") return CheckSettingsMenu();
   string dir=Path.Combine(Path.GetTempPath(),"Pulse-check-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
   try {
    string file=Path.Combine(dir,"preferences.txt");
    File.WriteAllLines(file,new[]{"taskbar-v1","-5","temperature"});
    var p=Preferences.Load(file); Check(p.Offset==-5 && p.CpuMode==0 && p.RamAlert==95 && p.StripWidth==208 && !p.SecondaryMonitors,"Migration preserves position and defaults");
    File.WriteAllLines(file,new[]{"taskbar-v1","-15","usage"});
    p=Preferences.Load(file); Check(p.CpuMode==1 && p.GpuMode==1 && p.Offset==-15,"Old usage setting migrates");
    p.RamMode=1; p.GpuMode=2; p.CpuAlert=88; p.Alerts=false; p.SecondaryMonitors=true; p.Save(file); p=Preferences.Load(file);
    Check(p.RamMode==1 && p.GpuMode==2 && p.CpuAlert==88 && !p.Alerts && p.Offset==-15 && p.StripWidth==158 && p.SecondaryMonitors,"Settings including extra monitors survive restart");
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
    Check(Sensors.GpuUsage(new[]{new Sensors.LoadSample("GPU Core",20),new Sensors.LoadSample("D3D 3D",60)})==20,"GPU driver reading takes priority");
    Check(Sensors.GpuUsage(new[]{new Sensors.LoadSample("GPU Core",null),new Sensors.LoadSample("D3D 3D",30),new Sensors.LoadSample("D3D Compute 0",45),new Sensors.LoadSample("D3D Video Codec Engine",80)})==80,"Windows fallback picks busiest engine without summing");
    Check(Sensors.GpuUsage(new[]{new Sensors.LoadSample("GPU Core",0),new Sensors.LoadSample("D3D 3D",20)})==0,"Zero driver load remains valid");
    Check(Sensors.GpuUsage(new[]{new Sensors.LoadSample("GPU Core",float.NaN),new Sensors.LoadSample("D3D Copy",float.PositiveInfinity),new Sensors.LoadSample("D3D 3D",15),new Sensors.LoadSample("GPU Memory Controller",99)})==15,"Invalid sensors and non-engine loads are excluded");
    Check(!Sensors.GpuUsage(new[]{new Sensors.LoadSample("D3D 3D",null),new Sensors.LoadSample("D3D Copy",-1),new Sensors.LoadSample("D3D Compute 0",101)}).HasValue,"No valid GPU data stays unavailable");
    Check(Sensors.GpuUsage(new[]{new Sensors.LoadSample("D3D 3D",0),new Sensors.LoadSample("D3D Compute 0",0)})==0,"Idle Windows engines show genuine zero");
    Check(Style.GpuToolbarText(0,null,35)=="35%","Taskbar automatically uses load when temperature disappears");
    Check(Style.GpuToolbarText(0,55,35)=="55°C","Taskbar returns to temperature when available");
    Check(Style.GpuToolbarText(1,55,35)=="35%","Explicit usage mode remains usage");
    Check(Style.GpuToolbarText(0,null,null)=="—" && Style.GpuToolbarText(0,null,0)=="0%","Missing data and zero load stay distinct on taskbar");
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
  static int CheckSettingsMenu() {
   Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
   Application.EnableVisualStyles(); Native.SetProcessDPIAware(); Exception failure=null; int opened=0;
   using(var host=new Toolbar(new string[0])) using(var tick=new System.Windows.Forms.Timer { Interval=150 }) {
    host.Options.SecondaryMonitors=true;
    // Run only with the installed app closed; no sensor access is needed.
    typeof(Toolbar).GetField("paused",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(host,true);
    DateTime deadline=DateTime.UtcNow.AddSeconds(8);
    host.Shown+=delegate {
     Check(host.WidgetBounds.Count()==Native.Taskbars(true).Count,"Each available taskbar gets one widget");
     foreach(var bounds in host.WidgetBounds) Check(Screen.FromRectangle(bounds).Bounds.Contains(bounds),"Widget fits its own monitor, including negative coordinates");
     host.ShowTaskbarMenu(new Point(500,500));
     Check(host.ContextMenuStrip.SourceControl==host,"First taskbar menu has an explicit input owner");
     host.ContextMenuStrip.Items[1].PerformClick(); tick.Start();
    };
    tick.Tick+=delegate {
     try {
      var dialog=Application.OpenForms.OfType<SettingsDialog>().FirstOrDefault();
      if(dialog==null) { if(DateTime.UtcNow>deadline) throw new Exception("Settings did not open from menu"); return; }
      Check(dialog.Visible && dialog.TopMost && dialog.Owner==host,"Settings visible above taskbar with stable owner");
      Check(!host.ContextMenuStrip.Visible,"Taskbar menu releases capture before dialog opens");
      if(opened==0) {
       dialog.Controls.OfType<CheckBox>().First(c=>c.Text.StartsWith("Mostrar")).Checked=false;
       dialog.Controls.OfType<Button>().First(b=>b.Text=="Cancelar").PerformClick(); opened++;
       host.BeginInvoke((Action)delegate {
        Check(host.Options.SecondaryMonitors,"Cancel preserves multi-monitor preference");
        host.ShowTaskbarMenu(new Point(500,500));
        Check(host.ContextMenuStrip.SourceControl==host,"Reopened menu keeps explicit input owner");
        host.ContextMenuStrip.Items[1].PerformClick();
       });
      } else {
       dialog.Controls.OfType<CheckBox>().First(c=>c.Text.StartsWith("Mostrar")).Checked=false;
       dialog.Controls.OfType<Button>().First(b=>b.Text=="Salvar").PerformClick(); tick.Stop(); host.BeginInvoke((Action)delegate { Check(!host.Options.SecondaryMonitors && host.WidgetBounds.Count()==1,"Disabling extra monitors removes secondary widget immediately"); host.Close(); });
      }
     } catch(Exception e) { failure=e; tick.Stop(); foreach(var dialog in Application.OpenForms.OfType<SettingsDialog>().ToArray()) dialog.Close(); host.BeginInvoke((Action)delegate { host.Close(); }); }
    };
    try { Application.Run(host); } catch(Exception e) { failure=e; host.Close(); }
   }
   if(failure!=null) { Console.Error.WriteLine(failure); return 1; }
   Console.WriteLine(count+" menu checks passed; cancel, reopen and save completed"); return 0;
  }
 }
}
