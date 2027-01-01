import ctypes as c, time, subprocess as sp, pathlib
u=c.windll.user32
h=int(sp.check_output(['powershell','-NoProfile','-Command','(Get-Process Astro-Win64-Shipping).MainWindowHandle.ToInt64()']))
assert h
p=sp.Popen([str(pathlib.Path(__file__).with_name('AstroCursorLock.exe'))])
try:
 time.sleep(.55)
 state='固定中' if u.GetForegroundWindow()==h else '待機中'
 hwnd=u.FindWindowW(None,'AstroCursorLock - '+state);assert hwnd
 pid=c.c_ulong();u.GetWindowThreadProcessId(hwnd,c.byref(pid));assert pid.value==p.pid
 for expected in ('一時停止中',state,'一時停止中',state):
  u.PostMessageW(hwnd,0x312,1,0);time.sleep(.12)
  assert u.FindWindowW(None,'AstroCursorLock - '+expected)==hwnd;print(expected)
 u.PostMessageW(hwnd,16,0,0);assert p.wait(2)==0;print('STATUS_PASS')
finally:
 if p.poll()==None:p.kill();p.wait()
