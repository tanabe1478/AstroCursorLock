"""Windows smoke test. Close AstroCursorLock and the game before running."""
import ctypes as c
import pathlib
import subprocess
import time

u = c.windll.user32
exe = pathlib.Path(__file__).resolve().parent / 'dist' / 'AstroCursorLock.exe'
p = subprocess.Popen([exe, '--settings'])

def find(labels, parent=0):
    for _ in range(60):
        for text in labels:
            h = u.FindWindowExW(parent, 0, None, text)
            owner = c.c_ulong()
            if h and u.GetWindowThreadProcessId(h, c.byref(owner)) and owner.value == p.pid:
                return h, text
        time.sleep(.05)
    raise AssertionError(labels)

def click(panel, label):
    grid = u.FindWindowExW(panel, 0, None, None)
    assert grid
    h, _ = find([label], grid)
    assert u.PostMessageW(h, 0xf5, 0, 0)  # BM_CLICK on native buttons
    time.sleep(.2)

try:
    title = ['AstroCursorLock 1.1']
    panel, _ = find(title)
    app, status = find(['AstroCursorLock - Waiting', 'AstroCursorLock - 待機中'])
    english = status.endswith('Waiting')
    for _ in range(2):
        click(panel, 'Pause' if english else '一時停止')
        find(['AstroCursorLock - Paused' if english else 'AstroCursorLock - 一時停止中'])
        click(panel, 'Resume' if english else '再開')
        find(['AstroCursorLock - Waiting' if english else 'AstroCursorLock - 待機中'])
        click(panel, '日本語' if english else 'English')
        english = not english
        panel, _ = find(title)
    u.PostMessageW(panel, 16, 0, 0)
    time.sleep(.2)
    assert p.poll() is None and not u.IsWindow(panel)
    u.PostMessageW(app, 16, 0, 0)
    assert p.wait(3) == 0
    print('TRAY_UI_PASS')
finally:
    if p.poll() is None:
        p.kill()
        p.wait()
