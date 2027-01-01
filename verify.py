# Two monitors, left secondary. Simulate moves only, never clicks.
import ctypes as c, time, subprocess as sp, pathlib
u=c.windll.user32
ja=(c.windll.kernel32.GetUserDefaultUILanguage() & 1023)==17
u.SetProcessDpiAwarenessContext(-4)
h=int(sp.check_output(['powershell','-NoProfile','-Command','(Get-Process Astro-Win64-Shipping).MainWindowHandle.ToInt64()']))
assert h and u.GetForegroundWindow()==h,'Run with ASTRONEER foreground'
def pos():
 pt=(c.c_long*2)();assert u.GetCursorPos(pt);return tuple(pt)
start=pos();p=None
left=u.GetSystemMetrics(76);w=u.GetSystemMetrics(78);height=u.GetSystemMetrics(79)
assert left<0 and u.GetSystemMetrics(77)==0
r=(c.c_long*4)();assert u.GetClientRect(h,r);u.MapWindowPoints(h,0,r,2);assert tuple(r)==(0,0,2560,1440)
def probe(x,expected):
 assert u.GetForegroundWindow()==h
 u.mouse_event(0xc001,int((x-left+.5)*65536/w),int(520.5*65536/height),0,0)
 a=pos();time.sleep(.045);b=pos();print(x,a,b);assert (a[0]==0 and b[0]>=0) if expected==0 else abs(a[0]-expected)<=1
try:
 probe(-80,-80);probe(120,120)
 p=sp.Popen([str(pathlib.Path(__file__).parent.joinpath("dist","AstroCursorLock.exe"))]);time.sleep(.55)
 hwnd=u.FindWindowW(None,'AstroCursorLock - 固定中' if ja else 'AstroCursorLock - Locked');assert hwnd
 pid=c.c_ulong();u.GetWindowThreadProcessId(hwnd,c.byref(pid));assert pid.value==p.pid
 for x in (-80,120,-800,240,-1):probe(x,max(x,0))
 for expected in (-80,0,-80,0):
  u.PostMessageW(hwnd,0x312,1,0);time.sleep(.13);probe(-80,expected)
 u.PostMessageW(hwnd,16,0,0);p.wait(2);probe(-80,-80);print('ASTRO_LOCK_PASS')
finally:
 if p and p.poll()==None:p.kill();p.wait()
 if u.GetForegroundWindow()==h:u.SetCursorPos(*start)
