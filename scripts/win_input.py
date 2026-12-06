"""Win32 window locator and keyboard/numpad-joystick input helper for VICE (x64sc.exe)."""

import ctypes
from ctypes import wintypes
import time

user32 = ctypes.windll.user32

WM_KEYDOWN = 0x0100
WM_KEYUP = 0x0101

VK_SPACE = 0x20
VK_RETURN = 0x0D
VK_F1 = 0x70
VK_F3 = 0x72
VK_F5 = 0x74
VK_F7 = 0x76
VK_NUMPAD0 = 0x60
VK_NUMPAD1 = 0x61
VK_NUMPAD2 = 0x62
VK_NUMPAD3 = 0x63
VK_NUMPAD4 = 0x64
VK_NUMPAD5 = 0x65
VK_NUMPAD6 = 0x66
VK_NUMPAD7 = 0x67
VK_NUMPAD8 = 0x68
VK_NUMPAD9 = 0x69
VK_G = 0x47


def find_vice_hwnd(pid=None):
    hwnds = []
    WNDENUMPROC = ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)

    def cb(hwnd, lparam):
        if user32.IsWindowVisible(hwnd):
            lpdwProcessId = wintypes.DWORD()
            user32.GetWindowThreadProcessId(hwnd, ctypes.byref(lpdwProcessId))
            if pid is None or lpdwProcessId.value == pid:
                length = user32.GetWindowTextLengthW(hwnd)
                if length > 0:
                    buf = ctypes.create_unicode_buffer(length + 1)
                    user32.GetWindowTextW(hwnd, buf, length + 1)
                    if "VICE" in buf.value:
                        hwnds.append((hwnd, buf.value))
        return True

    user32.EnumWindows(WNDENUMPROC(cb), 0)
    return hwnds[0][0] if hwnds else None


def post_key(hwnd, vk, hold=0.08):
    scan = user32.MapVirtualKeyW(vk, 0)
    lparam_down = (scan << 16) | 1
    lparam_up = (scan << 16) | 0xC0000001
    user32.PostMessageW(hwnd, WM_KEYDOWN, vk, lparam_down)
    time.sleep(hold)
    user32.PostMessageW(hwnd, WM_KEYUP, vk, lparam_up)
