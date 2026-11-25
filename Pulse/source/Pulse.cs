using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using LibreHardwareMonitor.Hardware;

namespace PulseApp {
 static class Program {
  public static string Root = AppDomain.CurrentDomain.BaseDirectory;
  [STAThread] static void Main(string[] args) {
   if(args.Length>1 && args[0]=="--layout") { Native.DumpTaskbar(args[1]); return; }
   if(args.Length>0 && (args[0]=="--exit" || args[0]=="--panel")) {
    try { using(var signal=EventWaitHandle.OpenExisting(args[0]=="--exit"?"Local\\PulseMonitor_Exit_v1":"Local\\PulseMonitor_Panel_v1")) signal.Set(); } catch {}
    return;
   }
   bool first; using (var mutex = new Mutex(true, "Local\\PulseMonitor_Andrey_v1", out first)) {
    if (!first) { MessageBox.Show("O Pulse já está aberto. Procure o ícone verde ao lado do relógio.", "Pulse"); return; }
    Native.SetProcessDPIAware();
    Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
    Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { Log(e.Exception); };
    try { Application.Run(new Toolbar(args)); } catch(Exception e) { Log(e); MessageBox.Show("Não foi possível abrir o Pulse. Consulte pulse-error.log na pasta do app.", "Pulse"); }
   }
  }
  public static void Log(Exception e) { try { File.WriteAllText(Path.Combine(Root,"pulse-error.log"), DateTime.Now+"\r\n"+e); } catch {} }
 }
 static class Native {
  public static void DumpTaskbar(string path) {
   IntPtr task=FindWindow("Shell_TrayWnd",null); var result=new StringBuilder();
   EnumWindowProc record=delegate(IntPtr h,IntPtr unused) {
    Rect r; GetWindowRect(h,out r); uint pid; GetWindowThreadProcessId(h,out pid);
    var cls=new StringBuilder(256); var title=new StringBuilder(256); GetClassName(h,cls,256); GetWindowText(h,title,256);
    result.AppendLine(h+" pid="+pid+" parent="+GetParent(h)+" class="+cls+" title="+title+" visible="+IsWindowVisible(h)+" style="+GetWindowLong(h,-16).ToString("X8")+" ex="+GetWindowLong(h,-20).ToString("X8")+" rect="+r.left+","+r.top+","+r.right+","+r.bottom); return true;
   };
   record(task,IntPtr.Zero); EnumChildWindows(task,record,IntPtr.Zero); File.WriteAllText(path,result.ToString());
  }
  [StructLayout(LayoutKind.Sequential)] public struct Rect { public int left,top,right,bottom; }
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr FindWindow(string cls,string title);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string title);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hwnd,out Rect rect);
  [DllImport("user32.dll")] public static extern IntPtr SetParent(IntPtr child,IntPtr parent);
  [DllImport("user32.dll")] public static extern IntPtr GetParent(IntPtr child);
  public delegate bool EnumWindowProc(IntPtr hwnd,IntPtr data);
  [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr parent,EnumWindowProc callback,IntPtr data);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hwnd);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr hwnd,StringBuilder name,int length);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr hwnd,StringBuilder name,int length);
  [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hwnd);
  [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr hwnd);
  [DllImport("user32.dll")] public static extern IntPtr SetCapture(IntPtr hwnd);
  [DllImport("user32.dll")] public static extern bool ReleaseCapture();
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hwnd);
  [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
  [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(PixelPoint point);
  [DllImport("user32.dll")] public static extern bool InvalidateRect(IntPtr hwnd,IntPtr rect,bool erase);
  [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr hwnd,uint key,byte alpha,uint flags);
  [StructLayout(LayoutKind.Sequential)] public struct PixelPoint { public int x,y; }
  [StructLayout(LayoutKind.Sequential)] public struct PixelSize { public int width,height; }
  [StructLayout(LayoutKind.Sequential,Pack=1)] public struct Blend { public byte operation,flags,alpha,format; }
  [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hwnd);
  [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
  [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
  [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
  [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr obj);
  [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
  [DllImport("gdi32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr CreateFont(int height,int width,int angle,int orientation,int weight,uint italic,uint underline,uint strike,uint charset,uint output,uint clip,uint quality,uint family,string face);
  [DllImport("gdi32.dll",CharSet=CharSet.Unicode)] public static extern int GetTextFace(IntPtr dc,int length,StringBuilder name);
  [DllImport("gdi32.dll",CharSet=CharSet.Unicode)] public static extern bool TextOut(IntPtr dc,int x,int y,string text,int length);
  [DllImport("gdi32.dll")] public static extern int SetBkMode(IntPtr dc,int mode);
  [DllImport("gdi32.dll")] public static extern uint SetTextColor(IntPtr dc,uint color);
  [DllImport("gdi32.dll")] public static extern bool GdiFlush();
  [StructLayout(LayoutKind.Sequential)] public struct DibInfo {
   public uint size; public int width,height; public ushort planes,bits;
   public uint compression,imageSize; public int xResolution,yResolution; public uint colorsUsed,colorsImportant,color;
  }
  [DllImport("gdi32.dll")] public static extern IntPtr CreateDIBSection(IntPtr dc,ref DibInfo info,uint usage,out IntPtr bits,IntPtr section,uint offset);
  [DllImport("user32.dll",SetLastError=true)] public static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr destination,IntPtr destinationPoint,ref PixelSize size,IntPtr source,ref PixelPoint sourcePoint,uint key,ref Blend blend,uint flags);
  [StructLayout(LayoutKind.Sequential)] public struct PaintStruct {
   public IntPtr hdc; public int erase; public Rect paint; public int restore,update;
   [MarshalAs(UnmanagedType.ByValArray,SizeConst=32)] public byte[] reserved;
  }
  [DllImport("user32.dll")] public static extern IntPtr BeginPaint(IntPtr hwnd,out PaintStruct paint);
  [DllImport("user32.dll")] public static extern bool EndPaint(IntPtr hwnd,ref PaintStruct paint);
  [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr hwnd,int index);
  [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr hwnd,int index,int value);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int width,int height,uint flags);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr h);
  [DllImport("kernel32.dll")] public static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
  [DllImport("kernel32.dll", CharSet=CharSet.Auto)] public static extern bool GlobalMemoryStatusEx(ref MemoryStatus m);
  [StructLayout(LayoutKind.Sequential)] public struct MemoryStatus {
   public uint length, load; public ulong total, available, pageTotal, pageAvailable, virtualTotal, virtualAvailable, extended;
  }
 }
 sealed class Reading {
  public float? CpuTemp, CpuLoad, GpuTemp, GpuLoad, Hotspot, GpuPower, Fan, VramUsed, VramTotal;
  public float RamLoad; public double RamUsed, RamTotal;
  public string CpuName="Processador", GpuName="Placa de vídeo", Error="";
  public bool Driver;
 }
 sealed class Sensors : IDisposable {
  Computer computer; long prevIdle, prevKernel, prevUser; bool baseline;
  public Sensors() {
   try {
    bool driver; using(var k=Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\PawnIO")) driver=k!=null;
    Driver=driver; computer=new Computer { IsCpuEnabled=driver, IsGpuEnabled=true };
    computer.Open();
   } catch(Exception e) { Error=e.Message; }
   try { using(var k=Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0")) CpuName=(string)k.GetValue("ProcessorNameString"); } catch {}
  }
  string CpuName="Processador", Error=""; bool Driver;
  static float? Value(IHardware h, SensorType type, string name) {
   var s=h.Sensors.FirstOrDefault(x=>x.SensorType==type && x.Name==name);
   return s!=null && s.Value.HasValue && !float.IsNaN(s.Value.Value) && !float.IsInfinity(s.Value.Value) ? s.Value : null;
  }
  static float? Temperature(float? value) { return value.HasValue && value>0 && value<125 ? value : null; }
  public Reading Read() {
   var r=new Reading { Driver=Driver, CpuName=CpuName.Trim(), Error=Error };
   long idle,kernel,user;
   if(Native.GetSystemTimes(out idle,out kernel,out user)) {
    long total=kernel-prevKernel+user-prevUser, rest=idle-prevIdle;
    if(baseline && total>0) r.CpuLoad=(float)Math.Max(0,Math.Min(100,100.0*(total-rest)/total));
    baseline=true; prevIdle=idle; prevKernel=kernel; prevUser=user;
   }
   var m=new Native.MemoryStatus(); m.length=(uint)Marshal.SizeOf(typeof(Native.MemoryStatus));
   if(Native.GlobalMemoryStatusEx(ref m)) { r.RamLoad=m.load; r.RamTotal=m.total/1073741824.0; r.RamUsed=(m.total-m.available)/1073741824.0; }
   if(computer!=null) foreach(var h in computer.Hardware) {
    try {
     h.Update();
     if(h.HardwareType==HardwareType.Cpu) { r.CpuName=h.Name; r.CpuTemp=Temperature(Value(h,SensorType.Temperature,"Core (Tctl/Tdie)")); }
     if(h.HardwareType==HardwareType.GpuAmd || h.HardwareType==HardwareType.GpuNvidia || h.HardwareType==HardwareType.GpuIntel) {
      r.GpuName=h.Name; r.GpuTemp=Temperature(Value(h,SensorType.Temperature,"GPU Core"));
      r.Hotspot=Temperature(Value(h,SensorType.Temperature,"GPU Hot Spot")); r.GpuLoad=Value(h,SensorType.Load,"GPU Core");
      r.GpuPower=Value(h,SensorType.Power,"GPU Package"); r.Fan=Value(h,SensorType.Fan,"GPU Fan");
      r.VramUsed=Value(h,SensorType.SmallData,"GPU Memory Used") ?? Value(h,SensorType.SmallData,"D3D Dedicated Memory Used");
      r.VramTotal=Value(h,SensorType.SmallData,"GPU Memory Total") ?? Value(h,SensorType.SmallData,"D3D Dedicated Memory Total");
     }
    } catch(Exception e) { r.Error=e.Message; }
   }
   return r;
  }
  public void Dispose() { if(computer!=null) computer.Close(); }
 }
 static class Style {
  public static readonly Color Bg=Color.FromArgb(25,27,31), Card=Color.FromArgb(33,36,41), Line=Color.FromArgb(53,57,64), Text=Color.FromArgb(235,238,243), Muted=Color.FromArgb(147,155,167), Accent=Color.FromArgb(137,219,184);
  public static readonly Font Small=new Font("Segoe UI",9f), Normal=new Font("Segoe UI",10f), Value=new Font("Segoe UI Semibold",13f), Title=new Font("Segoe UI Semibold",16f), Tiny=new Font("Segoe UI",8f);
  public static readonly Font ToolbarText=CreateToolbarFont();
  static Font CreateToolbarFont() {
   var font=new Font("Segoe UI Variable Text",13f,FontStyle.Regular,GraphicsUnit.Pixel);
   if(string.Equals(font.Name,"Segoe UI Variable Text",StringComparison.OrdinalIgnoreCase)) return font;
   font.Dispose(); return new Font("Segoe UI",12f,FontStyle.Regular,GraphicsUnit.Pixel);
  }
  public static GraphicsPath Rounded(RectangleF r,float radius) {
   var p=new GraphicsPath(); float d=radius*2;
   p.AddArc(r.X,r.Y,d,d,180,90); p.AddArc(r.Right-d,r.Y,d,d,270,90); p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90); p.AddArc(r.X,r.Bottom-d,d,d,90,90); p.CloseFigure(); return p;
  }
  public static void TextAt(Graphics g,string s,Font f,Color c,float x,float y) { using(var b=new SolidBrush(c)) g.DrawString(s,f,b,x,y); }
  public static void TextRight(Graphics g,string s,Font f,Color c,float right,float y) { var w=g.MeasureString(s,f); TextAt(g,s,f,c,right-w.Width,y); }
  public static Color Heat(float? t) { return t>=85 ? Color.FromArgb(255,149,135) : t>=75 ? Color.FromArgb(244,199,114) : Text; }
  public static string Temp(float? x) { return x.HasValue ? Math.Round(x.Value)+"°C" : "—"; }
  public static string Percent(float? x) { return x.HasValue ? Math.Round(x.Value)+"%" : "—"; }
  public static void Icon(Graphics g,int kind,float x,float y,Color color) {
   if(kind==1 || kind==2) {
    var state=g.Save(); g.TranslateTransform(x,y); g.ScaleTransform(.75f,.75f);
    using(var p=new Pen(color,1.35f)) {
     p.StartCap=LineCap.Round; p.EndCap=LineCap.Round; p.LineJoin=LineJoin.Round;
     if(kind==1) {
      // Lucide gpu: the same card/fans silhouette approved in the preview.
      using(var outline=new GraphicsPath()) {
       outline.AddLine(2,17,20,17); outline.AddArc(18,13,4,4,90,-90); outline.AddLine(22,15,22,7);
       outline.AddArc(18,5,4,4,0,-90); outline.AddLine(20,5,2,5); g.DrawPath(p,outline);
      }
      g.DrawLine(p,2,21,2,3);
      using(var connector=new GraphicsPath()) {
       connector.AddLine(7,17,7,20); connector.AddArc(7,19,2,2,180,-90); connector.AddLine(8,21,13,21);
       connector.AddArc(12,19,2,2,90,-90); connector.AddLine(14,20,14,17); g.DrawPath(p,connector);
      }
      g.DrawEllipse(p,14,9,4,4); g.DrawEllipse(p,6,9,4,4);
     } else {
      using(var outline=Rounded(new RectangleF(2,6,20,10),2)) g.DrawPath(p,outline);
      g.DrawLine(p,2,11,3.5f,11); g.DrawLine(p,20.5f,11,22,11);
      for(int chip=8;chip<=16;chip+=4) g.DrawLine(p,chip,12,chip,10);
      for(int contact=4;contact<=20;contact+=4) g.DrawLine(p,contact,18,contact,16);
     }
    }
    g.Restore(state); return;
   }
   using(var p=new Pen(color,1.3f)) {
    p.StartCap=LineCap.Round; p.EndCap=LineCap.Round;
    if(kind==0) {
     g.DrawRectangle(p,x+3,y+3,12,12); g.DrawRectangle(p,x+6,y+6,6,6);
     for(int i=0;i<3;i++) { float a=5+i*4; g.DrawLine(p,x+a,y,x+a,y+3); g.DrawLine(p,x+a,y+15,x+a,y+18); g.DrawLine(p,x,y+a,x+3,y+a); g.DrawLine(p,x+15,y+a,x+18,y+a); }
    } else if(kind==1) {
     g.DrawRectangle(p,x+1,y+3,16,11); g.DrawEllipse(p,x+6,y+5,7,7); g.DrawLine(p,x+4,y+15,x+4,y+17); g.DrawLine(p,x+7,y+15,x+7,y+17);
    } else {
     g.DrawRectangle(p,x,y+4,18,10); for(int i=0;i<3;i++) g.DrawRectangle(p,x+3+i*5,y+7,2,4);
     for(int i=0;i<5;i++) g.DrawLine(p,x+2+i*3,y+14,x+2+i*3,y+17);
    }
   }
  }
  public static void Bar(Graphics g,float x,float y,float w,float percent,Color color) {
   using(var b=new SolidBrush(Color.FromArgb(57,62,69))) using(var p=Rounded(new RectangleF(x,y,w,4),2)) g.FillPath(b,p);
   float fill=w*Math.Max(0,Math.Min(100,percent))/100; if(fill<4) return;
   using(var b=new SolidBrush(color)) using(var p=Rounded(new RectangleF(x,y,fill,4),2)) g.FillPath(b,p);
  }
 }
 sealed class TaskbarInk : IDisposable {
  IntPtr font; public string Face;
  public TaskbarInk() {
   font=Make("Segoe UI Variable Text",13);
   if(!string.Equals(Face,"Segoe UI Variable Text",StringComparison.OrdinalIgnoreCase)) { Native.DeleteObject(font); font=Make("Segoe UI",12); }
  }
  IntPtr Make(string face,int pixels) {
   IntPtr f=Native.CreateFont(-pixels,0,0,0,400,0,0,0,1,0,0,5,0,face), dc=Native.CreateCompatibleDC(IntPtr.Zero);
   IntPtr old=Native.SelectObject(dc,f); var selected=new StringBuilder(128); Native.GetTextFace(dc,128,selected); Face=selected.ToString(); Native.SelectObject(dc,old); Native.DeleteDC(dc); return f;
  }
  public Bitmap Label(string text,Color color) {
   // Rasterize through GDI at the reference app's exact pixel size, then turn
   // subpixel coverage into neutral alpha. GDI+ font substitution/metrics do
   // not match GDI's variable-font selection or tightly cropped ink bounds.
   using(var raster=new Bitmap(96,40,System.Drawing.Imaging.PixelFormat.Format32bppRgb)) {
    using(var g=Graphics.FromImage(raster)) {
     g.Clear(Color.Black); IntPtr dc=g.GetHdc(); IntPtr old=Native.SelectObject(dc,font);
     try { Native.SetBkMode(dc,1); Native.SetTextColor(dc,0xFFFFFF); Native.TextOut(dc,4,4,text,text.Length); Native.GdiFlush(); }
     finally { Native.SelectObject(dc,old); g.ReleaseHdc(dc); }
    }
    var bounds=new Rectangle(0,0,raster.Width,raster.Height); var data=raster.LockBits(bounds,System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format32bppRgb);
    byte[] bytes=new byte[data.Stride*raster.Height]; try { Marshal.Copy(data.Scan0,bytes,0,bytes.Length); } finally { raster.UnlockBits(data); }
    int left=raster.Width,top=raster.Height,right=-1,bottom=-1;
    for(int y=0;y<raster.Height;y++) for(int x=0;x<raster.Width;x++) {
     int p=y*data.Stride+x*4; if(bytes[p]+bytes[p+1]+bytes[p+2]==0) continue;
     left=Math.Min(left,x); right=Math.Max(right,x); top=Math.Min(top,y); bottom=Math.Max(bottom,y);
    }
    if(right<left) return new Bitmap(1,1);
    var mask=new Bitmap(right-left+1,bottom-top+1,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
    for(int y=top;y<=bottom;y++) for(int x=left;x<=right;x++) { int p=y*data.Stride+x*4; int coverage=(bytes[p]+bytes[p+1]+bytes[p+2])/3; mask.SetPixel(x-left,y-top,Color.FromArgb(coverage,color)); }
    return mask;
   }
  }
  public void Dispose() { if(font!=IntPtr.Zero) { Native.DeleteObject(font); font=IntPtr.Zero; } }
 }
 class Surface : Form {
  protected bool BorderVisible=true;
  public Surface() {
   FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; TopMost=true; BackColor=Style.Bg;
   DoubleBuffered=true; AutoScaleMode=AutoScaleMode.None; StartPosition=FormStartPosition.Manual;
  }
  protected override CreateParams CreateParams { get { var p=base.CreateParams; p.ExStyle |= 0x80; return p; } }
  protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); if(Width>0 && Height>0) using(var p=Style.Rounded(new RectangleF(0,0,Width,Height),12)) { var old=Region; Region=new Region(p); if(old!=null) old.Dispose(); } }
  protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); e.Graphics.SmoothingMode=SmoothingMode.AntiAlias; if(BorderVisible) using(var p=Style.Rounded(new RectangleF(.5f,.5f,Width-1,Height-1),12)) using(var pen=new Pen(Style.Line)) e.Graphics.DrawPath(pen,p); }
 }
 sealed class TaskbarWidget : NativeWindow, IDisposable {
  Toolbar owner; Bitmap buffer;
  IntPtr memory,bitmap,previous,pixels; byte[] upload;
  public int PaintCount; public bool AlphaUpdated;
  public TaskbarWidget(Toolbar owner,IntPtr parent) {
   this.owner=owner; buffer=new Bitmap(owner.Width,owner.Height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
   upload=new byte[owner.Width*owner.Height*4]; memory=Native.CreateCompatibleDC(IntPtr.Zero);
   var dib=new Native.DibInfo { size=40,width=owner.Width,height=-owner.Height,planes=1,bits=32 };
   bitmap=Native.CreateDIBSection(memory,ref dib,0,out pixels,IntPtr.Zero,0);
   if(bitmap==IntPtr.Zero || pixels==IntPtr.Zero) throw new System.ComponentModel.Win32Exception();
   previous=Native.SelectObject(memory,bitmap);
   var cp=new CreateParams { Caption="Pulse — CPU, GPU e RAM", Parent=parent, X=0,Y=0,Width=owner.Width,Height=owner.Height,
    Style=0x40000000 | 0x04000000, ExStyle=0x08080000 };
   CreateHandle(cp);
  }
  protected override void WndProc(ref Message m) {
   if(m.Msg==0x21) { m.Result=(IntPtr)3; return; } // MA_NOACTIVATE: don't activate Explorer before toggling the panel.
   if(m.Msg==0x84) { m.Result=(IntPtr)1; return; } // HTCLIENT across the clickable strip.
   if(m.Msg==0x14) { m.Result=(IntPtr)1; return; }
   if(m.Msg==0xF) {
    Native.PaintStruct ps; Native.BeginPaint(Handle,out ps); Native.EndPaint(Handle,ref ps);
    Repaint();
    m.Result=IntPtr.Zero; return;
   }
   if(m.Msg==0x201) { Native.SetCapture(Handle); owner.WidgetDown(); m.Result=IntPtr.Zero; return; }
   if(m.Msg==0x200 && (m.WParam.ToInt64()&1)!=0) { owner.WidgetMove(); m.Result=IntPtr.Zero; return; }
   if(m.Msg==0x202) { try { owner.WidgetUp(); } finally { Native.ReleaseCapture(); } m.Result=IntPtr.Zero; return; }
   if(m.Msg==0x215 || m.Msg==0x1F) { owner.WidgetCancel(); m.Result=IntPtr.Zero; return; }
   if(m.Msg==0x7B) { owner.ContextMenuStrip.Show(Cursor.Position); m.Result=IntPtr.Zero; return; }
   base.WndProc(ref m);
  }
  public void Repaint() {
   if(Handle==IntPtr.Zero || buffer==null) return;
   PaintCount++;
   // Alpha 1 is visually imperceptible and makes empty spaces accept clicks,
   // just like the reference widget. Keep premultiplied pixels intact for DWM.
   using(var g=Graphics.FromImage(buffer)) { g.Clear(Color.FromArgb(1,0,0,0)); owner.DrawWidget(g); }
   var data=buffer.LockBits(new Rectangle(0,0,buffer.Width,buffer.Height),System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
   try { Marshal.Copy(data.Scan0,upload,0,upload.Length); Marshal.Copy(upload,0,pixels,upload.Length); } finally { buffer.UnlockBits(data); }
   IntPtr screen=Native.GetDC(IntPtr.Zero);
   try {
    var size=new Native.PixelSize { width=buffer.Width,height=buffer.Height }; var origin=new Native.PixelPoint();
    var blend=new Native.Blend { operation=0,flags=0,alpha=255,format=1 };
    AlphaUpdated=Native.UpdateLayeredWindow(Handle,screen,IntPtr.Zero,ref size,memory,ref origin,0,ref blend,2);
    if(!AlphaUpdated) Program.Log(new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(),"Não foi possível atualizar a transparência do Pulse."));
   } finally {
    if(screen!=IntPtr.Zero) Native.ReleaseDC(IntPtr.Zero,screen);
   }
  }
  public void SavePreview(string path) { buffer.Save(path); }
  public void Dispose() {
   if(Handle!=IntPtr.Zero) DestroyHandle(); if(buffer!=null) { buffer.Dispose(); buffer=null; }
   if(previous!=IntPtr.Zero) Native.SelectObject(memory,previous);
   if(bitmap!=IntPtr.Zero) Native.DeleteObject(bitmap); if(memory!=IntPtr.Zero) Native.DeleteDC(memory);
   previous=bitmap=memory=IntPtr.Zero;
  }
 }
 sealed class Toolbar : Surface {
  Reading reading=new Reading(); Sensors sensors; System.Threading.Timer poll; int busy; bool quitting,paused,dragging,showUsage;
  Point start,origin; NotifyIcon tray; Details details; ToolTip tips=new ToolTip(); Icon appIcon;
  IntPtr taskbar=IntPtr.Zero; int horizontalOffset; bool attached; string neighborInfo="";
  TaskbarWidget widget; Point widgetDragStart; int widgetDragOffset;
  TaskbarInk ink=new TaskbarInk();
  int layoutChanges;
  bool pressed,panelVisibleAtPress;
  const int BatterySpace=190;
  EventWaitHandle exitSignal,panelSignal; RegisteredWaitHandle exitWait,panelWait;
  string[] arguments; int samples; double maxPrivate, maxWorking; DateTime testStart; TimeSpan testCpu;
  string SettingsFile { get { return Path.Combine(Program.Root,"preferences.txt"); } }
  public Toolbar(string[] args) {
   arguments=args; Text="Pulse — monitor do PC"; AccessibleName="Pulse, monitor de CPU, GPU e RAM"; ClientSize=new Size(208,38);
   Cursor=Cursors.Hand; LoadSettings(); appIcon=MakeIcon(); Icon=appIcon;
   // The Form is only a message host. The visible taskbar control is a native
   // child created directly in Explorer, with no Form reparenting or z-order loop.
   Opacity=0; Location=new Point(-30000,-30000); BorderVisible=false;
   details=new Details(this); details.Icon=appIcon;
   var menu=new ContextMenuStrip(); menu.BackColor=Style.Bg; menu.ForeColor=Style.Text; menu.ShowImageMargin=false;
   menu.Items.Add("Abrir painel",null,delegate { ToggleDetails(); });
   var usage=new ToolStripMenuItem("Mostrar uso em vez de temperatura"); usage.CheckOnClick=true; usage.Checked=showUsage;
   usage.CheckedChanged+=delegate { showUsage=usage.Checked; SaveSettings(); RepaintWidget(); }; menu.Items.Add(usage);
   var pause=new ToolStripMenuItem("Pausar leituras"); pause.CheckOnClick=true;
   pause.CheckedChanged+=delegate { paused=pause.Checked; RepaintWidget(); details.Invalidate(); }; menu.Items.Add(pause);
   menu.Items.Add("Restaurar posição na barra",null,delegate { horizontalOffset=0; DockToTaskbar(); SaveSettings(); });
   menu.Items.Add(new ToolStripSeparator()); menu.Items.Add("Sair do Pulse",null,delegate { Close(); });
   ContextMenuStrip=menu;
   tray=new NotifyIcon { Icon=appIcon, Text="Pulse · monitor do PC", Visible=true, ContextMenuStrip=menu };
   tray.MouseClick+=delegate(object s,MouseEventArgs e) { if(e.Button==MouseButtons.Left) { Show(); ToggleDetails(); } };
   tips.SetToolTip(this,"CPU · GPU · RAM\nClique para detalhes · arraste na horizontal para mover · botão direito para opções");
   MouseDown+=delegate(object s,MouseEventArgs e) { if(e.Button==MouseButtons.Left) { start=Cursor.Position; origin=Location; dragging=false; Capture=true; } };
   MouseMove+=delegate(object s,MouseEventArgs e) { if(e.Button!=MouseButtons.Left || !Capture) return; var p=Cursor.Position; if(Math.Abs(p.X-start.X)>4) dragging=true; if(dragging) { details.Hide(); Location=new Point(origin.X+p.X-start.X,origin.Y); } };
   MouseUp+=delegate(object s,MouseEventArgs e) { if(e.Button!=MouseButtons.Left) return; Capture=false; if(dragging) { horizontalOffset=Math.Min(0,horizontalOffset+Left-origin.X); DockToTaskbar(); SaveSettings(); dragging=false; } else ToggleDetails(); };
   Shown+=delegate {
    DockToTaskbar(); testStart=DateTime.UtcNow; testCpu=Process.GetCurrentProcess().TotalProcessorTime;
    exitSignal=new EventWaitHandle(false,EventResetMode.AutoReset,"Local\\PulseMonitor_Exit_v1");
    panelSignal=new EventWaitHandle(false,EventResetMode.AutoReset,"Local\\PulseMonitor_Panel_v1");
    exitWait=ThreadPool.RegisterWaitForSingleObject(exitSignal,delegate { if(!quitting && IsHandleCreated) BeginInvoke((Action)Close); },null,-1,false);
    panelWait=ThreadPool.RegisterWaitForSingleObject(panelSignal,delegate { if(!quitting && IsHandleCreated) BeginInvoke((Action)delegate { Show(); ToggleDetails(); }); },null,-1,false);
    poll=new System.Threading.Timer(Poll,null,0,2000);
   };
   SystemEvents.DisplaySettingsChanged+=DisplayChanged;
  }
  void DisplayChanged(object sender,EventArgs e) { if(!quitting && IsHandleCreated) BeginInvoke((Action)delegate { DockToTaskbar(); if(details.Visible) PositionDetails(); }); }
  public Reading Current { get { return reading; } } public bool Paused { get { return paused; } }
  public Rectangle ScreenBounds { get { Native.Rect r; if(widget!=null && Native.GetWindowRect(widget.Handle,out r)) return Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom); return Screen.PrimaryScreen.WorkingArea; } }
  public void WidgetDown() { pressed=true; panelVisibleAtPress=details.Visible; widgetDragStart=Cursor.Position; widgetDragOffset=horizontalOffset; dragging=false; }
  public void WidgetMove() { if(!pressed) return; int delta=Cursor.Position.X-widgetDragStart.X; if(Math.Abs(delta)>System.Windows.Forms.SystemInformation.DragSize.Width) dragging=true; if(dragging) { horizontalOffset=Math.Min(0,widgetDragOffset+delta); details.Hide(); DockToTaskbar(); } }
  public void WidgetUp() {
   if(!pressed) return; pressed=false;
   if(dragging) { dragging=false; SaveSettings(); return; }
   if(!ScreenBounds.Contains(Cursor.Position)) return;
   bool close=panelVisibleAtPress;
   BeginInvoke((Action)delegate { if(quitting) return; if(close) details.Hide(); else OpenDetails(); });
  }
  public void WidgetCancel() { pressed=false; dragging=false; }
  void RepaintWidget() { if(widget!=null) widget.Repaint(); }
  public void ToggleDetails() { if(details.Visible) details.Hide(); else OpenDetails(); }
  void OpenDetails() { PositionDetails(); details.Show(); Native.SetForegroundWindow(details.Handle); details.Activate(); details.Invalidate(); }
  void PositionDetails() { var bounds=ScreenBounds; var a=Screen.FromRectangle(bounds).WorkingArea; int x=Math.Max(a.Left,Math.Min(a.Right-details.Width,bounds.Right-details.Width)); int y=bounds.Top-details.Height-10; if(y<a.Top) y=Math.Min(a.Bottom-details.Height,bounds.Bottom+10); details.Location=new Point(x,y); }
  void DockToTaskbar() {
   var parent=Native.FindWindow("Shell_TrayWnd",null);
   if(parent==IntPtr.Zero) return;
   if(taskbar!=parent || !attached) {
    taskbar=parent;
    if(widget!=null) widget.Dispose(); widget=new TaskbarWidget(this,parent);
    attached=Native.GetParent(widget.Handle)==parent;
    if(!attached) { Hide(); Program.Log(new InvalidOperationException("Não foi possível integrar à barra de tarefas. Execute o Pulse fora de um ambiente isolado.")); return; }
    var oldRegion=Region; Region=null; if(oldRegion!=null) oldRegion.Dispose();
   }
   Native.Rect t,n; if(!Native.GetWindowRect(parent,out t)) return;
   var trayWindow=Native.FindWindowEx(parent,IntPtr.Zero,"TrayNotifyWnd",null);
   int right=t.right-t.left-220;
   if(trayWindow!=IntPtr.Zero && Native.GetWindowRect(trayWindow,out n) && n.left>t.left) right=n.left-t.left;
   // Leave the user's existing battery indicator to the right. If another
   // process exposes a taskbar child window, use its actual left edge.
   int trayLeft=right, neighborLeft=right; uint shellPid; Native.GetWindowThreadProcessId(parent,out shellPid);
   uint ourPid=(uint)Process.GetCurrentProcess().Id; var neighbors=new StringBuilder();
   Native.EnumChildWindows(parent,delegate(IntPtr h,IntPtr unused) {
    uint pid; Native.GetWindowThreadProcessId(h,out pid); Native.Rect r;
    if(pid==ourPid || pid==shellPid || !Native.IsWindowVisible(h) || !Native.GetWindowRect(h,out r)) return true;
    int width=r.right-r.left;
    if(width<8 || width>(t.right-t.left)/2 || r.bottom<=t.top || r.top>=t.bottom || r.left<t.left || r.left>=t.left+trayLeft) return true;
    var cls=new StringBuilder(256); var title=new StringBuilder(256); Native.GetClassName(h,cls,256); Native.GetWindowText(h,title,256);
    neighbors.AppendLine(pid+" | "+cls+" | "+title+" | "+r.left+","+r.top+","+width+","+(r.bottom-r.top));
    neighborLeft=Math.Min(neighborLeft,r.left-t.left); return true;
   },IntPtr.Zero);
   neighborInfo=neighbors.ToString();
   right=neighborLeft<trayLeft?neighborLeft:trayLeft-BatterySpace;
   int x=Math.Max(0,Math.Min(t.right-t.left-Width,right-Width-10+horizontalOffset));
   int y=Math.Max(0,(t.bottom-t.top-Height)/2);
   Native.Rect current; Native.GetWindowRect(widget.Handle,out current);
   // Never raise/reposition the control on a sensor refresh when layout has
   // not changed. NOZORDER also prevents disturbing the existing battery widget.
   bool firstShow=!Native.IsWindowVisible(widget.Handle);
   if(firstShow || current.left!=t.left+x || current.top!=t.top+y || current.right-current.left!=Width || current.bottom-current.top!=Height) {
    layoutChanges++; Native.SetWindowPos(widget.Handle,IntPtr.Zero,x,y,Width,Height,firstShow?0x50u:0x214u);
   }
   bool light=false; try { using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")) light=Convert.ToInt32(k.GetValue("SystemUsesLightTheme",0))==1; } catch {}
   BackColor=light?Color.FromArgb(240,240,240):Color.FromArgb(32,32,32);
  }
  void LoadSettings() { try { var s=File.ReadAllLines(SettingsFile); if(s[0]=="taskbar-v1") { horizontalOffset=Math.Min(0,int.Parse(s[1])); showUsage=s.Length>2 && s[2]=="usage"; } } catch {} }
  void SaveSettings() { try { File.WriteAllLines(SettingsFile,new[]{"taskbar-v1",horizontalOffset.ToString(),showUsage?"usage":"temperature"}); } catch {} }
  void Poll(object state) {
   if(quitting || paused || Interlocked.Exchange(ref busy,1)==1) return;
   try {
    if(sensors==null) sensors=new Sensors(); var next=sensors.Read();
    if(!quitting && IsHandleCreated) BeginInvoke((Action)delegate { if(quitting) return; reading=next; if(!dragging) DockToTaskbar(); RepaintWidget(); if(details.Visible) details.Invalidate(); SampleTest(); });
   } catch(Exception e) { Program.Log(e); } finally { Interlocked.Exchange(ref busy,0); }
  }
  void SampleTest() {
   if(arguments.Length==0) return;
   using(var p=Process.GetCurrentProcess()) { p.Refresh(); maxPrivate=Math.Max(maxPrivate,p.PrivateMemorySize64/1048576.0); maxWorking=Math.Max(maxWorking,p.WorkingSet64/1048576.0); }
   samples++;
   if(arguments[0]=="--live-diagnostic" && samples==10) {
    var area=ScreenBounds;
    bool padding=widget!=null && Native.WindowFromPoint(new Native.PixelPoint { x=area.Left+2,y=area.Top+2 })==widget.Handle;
    bool gap=widget!=null && Native.WindowFromPoint(new Native.PixelPoint { x=area.Left+53,y=area.Top+19 })==widget.Handle;
    File.WriteAllText(arguments[1],Diagnostic()+"\r\nwidget_visible="+(widget!=null && Native.IsWindowVisible(widget.Handle))+"\r\npaint_count="+(widget==null?0:widget.PaintCount)+"\r\nalpha_updated="+(widget!=null && widget.AlphaUpdated)+"\r\nhit_test_padding="+padding+"\r\nhit_test_gap="+gap+"\r\nlayout_changes="+layoutChanges+"\r\nneighbors:\r\n"+neighborInfo);
    if(widget!=null) widget.SavePreview(Path.ChangeExtension(arguments[1],"png"));
   }
   if(arguments[0]=="--capture" && samples>=3) {
    string target=arguments.Length>1?arguments[1]:Program.Root;
    Directory.CreateDirectory(target); PositionDetails(); details.Show(this);
    using(var b=new Bitmap(Width,Height)) { DrawToBitmap(b,ClientRectangle); b.Save(Path.Combine(target,"toolbar.png")); }
    using(var b=new Bitmap(details.Width,details.Height)) { details.DrawToBitmap(b,details.ClientRectangle); b.Save(Path.Combine(target,"panel.png")); }
    File.WriteAllText(Path.Combine(target,"capture.txt"),Diagnostic()+"\r\nneighbors:\r\n"+neighborInfo); Close();
   }
   if(arguments[0]=="--diagnostic" && (DateTime.UtcNow-testStart).TotalSeconds>=30) { File.WriteAllText(arguments[1],Diagnostic()); Close(); }
  }
  string Diagnostic() {
   using(var p=Process.GetCurrentProcess()) { p.Refresh(); double seconds=(DateTime.UtcNow-testStart).TotalSeconds;
    return "samples="+samples+"\r\nelapsed_seconds="+seconds.ToString("F1",CultureInfo.InvariantCulture)+"\r\nmax_private_MB="+maxPrivate.ToString("F1",CultureInfo.InvariantCulture)+"\r\nmax_working_set_MB="+maxWorking.ToString("F1",CultureInfo.InvariantCulture)+"\r\naverage_CPU_percent="+((p.TotalProcessorTime-testCpu).TotalSeconds/seconds/Environment.ProcessorCount*100).ToString("F3",CultureInfo.InvariantCulture)+"\r\ntaskbar_attached="+(widget!=null && Native.GetParent(widget.Handle)==taskbar && taskbar!=IntPtr.Zero)+"\r\nwidget_screen_bounds="+ScreenBounds+"\r\nCPU="+reading.CpuName+"\r\nCPU_load="+reading.CpuLoad+"\r\nCPU_temperature="+reading.CpuTemp+"\r\nGPU="+reading.GpuName+"\r\nGPU_temperature="+reading.GpuTemp+"\r\nGPU_load="+reading.GpuLoad+"\r\nRAM_percent="+reading.RamLoad+"\r\nPawnIO_installed="+reading.Driver+"\r\nsensor_error="+reading.Error;
   }
  }
  protected override void OnPaint(PaintEventArgs e) {
   base.OnPaint(e); DrawWidget(e.Graphics);
  }
  public void DrawWidget(Graphics g) {
   g.SmoothingMode=SmoothingMode.AntiAlias; g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   bool light=BackColor.GetBrightness()>.5f; Color muted=light?Color.Black:Color.White, normal=muted;
   for(int i=0;i<3;i++) {
    int x=5+i*65;
    var iconState=g.Save(); g.TranslateTransform(x+(i==2?2:0),i==0?12:11); float iconScale=i==0?.78f:16f/18f; g.ScaleTransform(iconScale,iconScale); Style.Icon(g,i,0,0,muted); g.Restore(iconState);
    string text=i==0?(showUsage?Style.Percent(reading.CpuLoad):Style.Temp(reading.CpuTemp)):i==1?(showUsage?Style.Percent(reading.GpuLoad):Style.Temp(reading.GpuTemp)):Math.Round(reading.RamLoad)+"%";
    Color color=i==0?Style.Heat(reading.CpuTemp):i==1?Style.Heat(reading.GpuTemp):Style.Text; if(color==Style.Text) color=normal;
    using(var label=ink.Label(text,paused?Style.Muted:color)) {
     int labelY=(Height-label.Height)/2;
     if(text.EndsWith("°C",StringComparison.Ordinal)) using(var digits=ink.Label(text.Substring(0,text.Length-2),color)) labelY=(Height-digits.Height)/2-(label.Height-digits.Height);
     g.DrawImageUnscaled(label,x+(i==0?19:i==1?21:25),labelY);
    }
   }
   using(var pen=new Pen(muted,1.2f)) { g.DrawLine(pen,194,17,198,21); g.DrawLine(pen,198,21,202,17); }
  }
  static Icon MakeIcon() {
   using(var b=new Bitmap(32,32)) using(var g=Graphics.FromImage(b)) {
    g.SmoothingMode=SmoothingMode.AntiAlias; g.Clear(Color.Transparent);
    using(var brush=new SolidBrush(Style.Bg)) using(var path=Style.Rounded(new RectangleF(0,0,32,32),8)) g.FillPath(brush,path);
    using(var pen=new Pen(Style.Accent,2.5f)) { pen.LineJoin=LineJoin.Round; g.DrawLines(pen,new[]{new Point(5,17),new Point(11,17),new Point(14,9),new Point(18,24),new Point(22,15),new Point(27,15)}); }
    IntPtr h=b.GetHicon(); try { using(var icon=Icon.FromHandle(h)) return (Icon)icon.Clone(); } finally { Native.DestroyIcon(h); }
   }
  }
  protected override void OnFormClosing(FormClosingEventArgs e) {
   quitting=true; if(poll!=null) poll.Dispose(); SystemEvents.DisplaySettingsChanged-=DisplayChanged;
   if(widget!=null) { widget.Dispose(); widget=null; }
   ink.Dispose();
   if(exitWait!=null) exitWait.Unregister(null); if(panelWait!=null) panelWait.Unregister(null);
   if(exitSignal!=null) exitSignal.Dispose(); if(panelSignal!=null) panelSignal.Dispose();
   tray.Visible=false; tray.Dispose(); details.Dispose(); tips.Dispose(); SaveSettings();
   // The poll worker owns the sensor library; never close it during an update.
   var stop=DateTime.UtcNow.AddSeconds(3); while(Volatile.Read(ref busy)==1 && DateTime.UtcNow<stop) Thread.Sleep(20);
   if(sensors!=null && Volatile.Read(ref busy)==0) sensors.Dispose();
   appIcon.Dispose(); base.OnFormClosing(e);
  }
 }
 sealed class Details : Surface {
  Toolbar owner; Button sensorButton; ToolTip tip=new ToolTip();
  System.Windows.Forms.Timer outsideClick=new System.Windows.Forms.Timer(); bool previousDown;
  public Details(Toolbar owner) {
   this.owner=owner; Text="Pulse — detalhes"; AccessibleName="Detalhes do monitor Pulse"; ClientSize=new Size(344,448); KeyPreview=true;
   var close=ButtonAt("×",302,14,26,26); close.Font=new Font("Segoe UI",11); close.AccessibleName="Fechar painel"; close.Click+=delegate { Hide(); };
   sensorButton=ButtonAt("Ativar temperatura da CPU ↗",18,370,308,30); sensorButton.ForeColor=Style.Accent;
   sensorButton.Click+=delegate { Process.Start(new ProcessStartInfo("https://pawnio.eu/") { UseShellExecute=true }); };
   tip.SetToolTip(sensorButton,"O sensor da CPU precisa do driver oficial PawnIO e execução como administrador. O Pulse não instala drivers automaticamente.");
   Deactivate+=delegate { if(!(owner.ScreenBounds.Contains(Cursor.Position) && (Native.GetAsyncKeyState(1)&0x8000)!=0)) Hide(); };
   outsideClick.Interval=75;
   outsideClick.Tick+=delegate {
    bool down=(Native.GetAsyncKeyState(1)&0x8000)!=0 || (Native.GetAsyncKeyState(2)&0x8000)!=0;
    if(down && !previousDown && !Bounds.Contains(Cursor.Position) && !owner.ScreenBounds.Contains(Cursor.Position)) Hide();
    previousDown=down;
   };
   VisibleChanged+=delegate { previousDown=(Native.GetAsyncKeyState(1)&0x8000)!=0; outsideClick.Enabled=Visible; };
  }
  protected override bool ProcessCmdKey(ref Message msg,Keys keyData) { if(keyData==Keys.Escape) { Hide(); return true; } return base.ProcessCmdKey(ref msg,keyData); }
  protected override void OnFormClosing(FormClosingEventArgs e) { if(e.CloseReason==CloseReason.UserClosing) { e.Cancel=true; Hide(); } base.OnFormClosing(e); }
  Button ButtonAt(string text,int x,int y,int w,int h) {
   var b=new Button { Text=text, Location=new Point(x,y), Size=new Size(w,h), FlatStyle=FlatStyle.Flat, BackColor=Style.Bg, ForeColor=Style.Muted, Font=Style.Small, Cursor=Cursors.Hand, TabStop=true };
   b.FlatAppearance.BorderSize=0; b.FlatAppearance.MouseOverBackColor=Style.Card; Controls.Add(b); return b;
  }
  void Tile(Graphics g,int y,string label,string name,float? temp,float? load,int icon) {
   using(var b=new SolidBrush(Style.Card)) using(var path=Style.Rounded(new RectangleF(16,y,312,105),10)) g.FillPath(b,path);
   Style.Icon(g,icon,30,y+15,Style.Accent); Style.TextAt(g,label,Style.Small,Style.Muted,57,y+15);
   Style.TextRight(g,Style.Temp(temp),Style.Value,Style.Heat(temp),313,y+11);
   string model=name.Replace("AMD ","").Replace("8-Core Processor","").Trim();
   Style.TextAt(g,model,Style.Normal,Style.Text,29,y+39);
   Style.TextAt(g,"Uso",Style.Small,Style.Muted,29,y+68); Style.TextRight(g,Style.Percent(load),Style.Small,Style.Text,313,y+68);
   Style.Bar(g,30,y+91,282,load ?? 0,Style.Accent);
  }
  protected override void OnPaint(PaintEventArgs e) {
   base.OnPaint(e); var g=e.Graphics; var r=owner.Current; g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
   Style.TextAt(g,"pulse",Style.Title,Style.Text,20,14);
   using(var b=new SolidBrush(owner.Paused?Style.Muted:Style.Accent)) g.FillEllipse(b,22,50,5,5);
   Style.TextAt(g,owner.Paused?"Leituras pausadas":"Seu PC, agora",Style.Small,Style.Muted,33,44);
   Tile(g,76,"PROCESSADOR",r.CpuName,r.CpuTemp,r.CpuLoad,0);
   Tile(g,191,"PLACA DE VÍDEO",r.GpuName,r.GpuTemp,r.GpuLoad,1);
   using(var b=new SolidBrush(Style.Card)) using(var path=Style.Rounded(new RectangleF(16,306,312,55),10)) g.FillPath(b,path);
   Style.Icon(g,2,30,320,Style.Muted); Style.TextAt(g,"RAM",Style.Small,Style.Muted,57,319);
   Style.TextRight(g,r.RamUsed.ToString("F1")+" / "+r.RamTotal.ToString("F1")+" GB",Style.Normal,Style.Text,313,316);
   Style.Bar(g,30,347,282,r.RamLoad,Style.Accent);
   sensorButton.Visible=!r.CpuTemp.HasValue;
   if(r.CpuTemp.HasValue) {
    string hotspot=r.Hotspot.HasValue?"Hotspot "+Style.Temp(r.Hotspot):"Hotspot —";
    string power=r.GpuPower.HasValue?Math.Round(r.GpuPower.Value)+" W":"— W";
    Style.TextAt(g,hotspot+"   ·   GPU "+power,Style.Small,Style.Muted,24,378);
   }
   string status=owner.Paused?"PAUSADO":r.Error.Length>0?"ALGUNS SENSORES INDISPONÍVEIS":"ATUALIZA A CADA 2 S";
   Style.TextAt(g,status,Style.Tiny,Style.Muted,22,418);
   Style.TextRight(g,"Clique fora para fechar",Style.Tiny,Style.Muted,323,418);
  }
  protected override void Dispose(bool disposing) { if(disposing) { outsideClick.Dispose(); tip.Dispose(); } base.Dispose(disposing); }
 }
}
