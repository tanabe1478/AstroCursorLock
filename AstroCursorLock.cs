using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;

class LockWindow : Form {
 [StructLayout(LayoutKind.Sequential)] struct Rect { public int left,top,right,bottom; }
 [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr value);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
 [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out Rect r);
 [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Point pt);
 delegate IntPtr MouseProc(int code,IntPtr msg,IntPtr data);
 [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int id,MouseProc cb,IntPtr module,uint thread);
 [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string name);
 [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
 [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr msg,IntPtr data);
 [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll")] static extern bool GetCursorPos(out Point pos);
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,int mods,int key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 readonly NotifyIcon tray=new NotifyIcon();
 readonly ToolStripMenuItem pause=new ToolStripMenuItem();
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 bool paused,hotkey,game;
 int lastPid;
 IntPtr lastWindow;
 Rect bounds;
 IntPtr hook,active;
 MouseProc callback;
 bool warping;
 bool Clamp(int x,int y){
  int cx=Math.Max(bounds.left,Math.Min(bounds.right-1,x));
  int cy=Math.Max(bounds.top,Math.Min(bounds.bottom-1,y));
  if(cx==x && cy==y)return false;
  if(active==IntPtr.Zero || GetForegroundWindow()!=active)return false;
  warping=true;
  try {return SetCursorPos(cx,cy);}finally{warping=false;}
 }
 IntPtr OnMouse(int code,IntPtr msg,IntPtr data){
  if(code==0 && msg.ToInt32()==0x200 && !warping && active!=IntPtr.Zero &&
     Clamp(Marshal.ReadInt32(data),Marshal.ReadInt32(data,4)))return new IntPtr(1);
  return CallNextHookEx(hook,code,msg,data);
 }
 void Release(){
  active=IntPtr.Zero;
  if(hook!=IntPtr.Zero && UnhookWindowsHookEx(hook))hook=IntPtr.Zero;
 }
 bool Target(IntPtr h){
  if(paused || h==IntPtr.Zero || IsIconic(h))return false;
  int pid;GetWindowThreadProcessId(h,out pid);
  if(pid!=lastPid || h!=lastWindow){
   game=false;lastPid=pid;lastWindow=h;
   try {using(var p=Process.GetProcessById(pid)) game=String.Equals(p.ProcessName,"Astro-Win64-Shipping",StringComparison.OrdinalIgnoreCase) && p.MainWindowHandle==h;}
   catch(ArgumentException){} catch(InvalidOperationException){} catch(System.ComponentModel.Win32Exception){}
  }
  return game;
 }
 string UpdateClip(){
  IntPtr h=GetForegroundWindow();Rect r;Point origin=Point.Empty;
  if(!Target(h)||!GetClientRect(h,out r)||r.right<2||r.bottom<2||!ClientToScreen(h,ref origin)){
   Release();return paused?"一時停止中":"待機中";
  }
  r.left=origin.X;r.top=origin.Y;r.right+=origin.X;r.bottom+=origin.Y;
  if(hook==IntPtr.Zero)hook=SetWindowsHookEx(14,callback,GetModuleHandle(null),0);
  if(hook==IntPtr.Zero)return "固定失敗";
  active=h;bounds=r;
  Point pos;if(GetCursorPos(out pos))Clamp(pos.X,pos.Y);
  return "固定中";
 }
 void RefreshLock(){string label="AstroCursorLock - "+UpdateClip();if(tray.Text!=label){tray.Text=label;Text=label;}}
 void Toggle(){paused=!paused;pause.Text=(paused?"再開":"一時停止")+(hotkey?"  Ctrl+Alt+F10":"");RefreshLock();}
 protected override void WndProc(ref Message m){if(m.Msg==0x312 && m.WParam.ToInt32()==1){Toggle();return;}base.WndProc(ref m);}
 public LockWindow(){
  callback=OnMouse;
  Text="AstroCursorLock.Control";ShowInTaskbar=false;
  hotkey=RegisterHotKey(Handle,1,0x4003,(int)Keys.F10);
  var menu=new ContextMenuStrip();menu.Items.Add("ASTRONEER 専用").Enabled=false;
  menu.Items.Add(pause);pause.Click+=(s,e)=>Toggle();menu.Items.Add("終了",null,(s,e)=>Close());
  tray.ContextMenuStrip=menu;tray.Icon=SystemIcons.Application;tray.DoubleClick+=(s,e)=>Toggle();
  paused=true;Toggle();tray.Visible=true;
  timer.Interval=15;timer.Tick+=(s,e)=>RefreshLock();timer.Start();
 }
 void Cleanup(){timer.Stop();Release();if(hotkey && IsHandleCreated)UnregisterHotKey(Handle,1);tray.Dispose();timer.Dispose();}
 [STAThread] static void Main(){
  bool first;using(var guard=new Mutex(true,"Local\\AstroCursorLock.Tanab",out first)){
   if(!first)return;
   SetProcessDpiAwarenessContext(new IntPtr(-4));Application.EnableVisualStyles();
   Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
   using(var w=new LockWindow()){
    w.FormClosed+=(s,e)=>Application.ExitThread();
    try{Application.Run();}finally{w.Cleanup();}
   }
  }
 }
}
