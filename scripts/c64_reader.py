"""Win32 ReadProcessMemory helper to locate and read the C64's 64 KB RAM inside x64sc.exe without pausing VICE."""

import ctypes
import ctypes.wintypes

kernel32 = ctypes.windll.kernel32
PROCESS_VM_READ = 0x0010
PROCESS_QUERY_INFORMATION = 0x0400


class MEMORY_BASIC_INFORMATION(ctypes.Structure):
    _fields_ = [
        ("BaseAddress", ctypes.c_void_p),
        ("AllocationBase", ctypes.c_void_p),
        ("AllocationProtect", ctypes.wintypes.DWORD),
        ("PartitionId", ctypes.wintypes.WORD),
        ("RegionSize", ctypes.c_size_t),
        ("State", ctypes.wintypes.DWORD),
        ("Protect", ctypes.wintypes.DWORD),
        ("Type", ctypes.wintypes.DWORD),
    ]


kernel32.OpenProcess.argtypes = [ctypes.wintypes.DWORD, ctypes.wintypes.BOOL, ctypes.wintypes.DWORD]
kernel32.OpenProcess.restype = ctypes.c_void_p
kernel32.VirtualQueryEx.argtypes = [ctypes.c_void_p, ctypes.c_void_p, ctypes.POINTER(MEMORY_BASIC_INFORMATION), ctypes.c_size_t]
kernel32.VirtualQueryEx.restype = ctypes.c_size_t
kernel32.ReadProcessMemory.argtypes = [ctypes.c_void_p, ctypes.c_void_p, ctypes.c_void_p, ctypes.c_size_t, ctypes.POINTER(ctypes.c_size_t)]
kernel32.ReadProcessMemory.restype = ctypes.wintypes.BOOL
kernel32.CloseHandle.argtypes = [ctypes.c_void_p]
kernel32.CloseHandle.restype = ctypes.wintypes.BOOL

KFM_SIGS = [
    (0x8000, bytes.fromhex("78A2FF9AD8200A8620461320D18320091458")),
    (0xAD9D, bytes.fromhex("AD6205C901F05CAD86050A0A0AAABD2F")),
    (0xAC58, bytes.fromhex("AD2C051008A9008D2B058D2C05A004A9")),
]


class C64Reader:
    def __init__(self, pid, sigs=None):
        self.handle = kernel32.OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, False, pid)
        self.ram_base = None
        self.sigs = sigs or KFM_SIGS

    def find_ram(self):
        mbi = MEMORY_BASIC_INFORMATION()
        addr = 0
        s0_off, s0_bytes = self.sigs[0]
        writable = 0x04 | 0x08 | 0x40 | 0x80
        while kernel32.VirtualQueryEx(self.handle, ctypes.c_void_p(addr), ctypes.byref(mbi), ctypes.sizeof(mbi)):
            base = mbi.BaseAddress or 0
            if mbi.State == 0x1000 and (mbi.Protect & writable) != 0 and (mbi.Protect & 0x100) == 0:
                if 0x10000 <= mbi.RegionSize <= 0x4000000:
                    buf = ctypes.create_string_buffer(mbi.RegionSize)
                    read = ctypes.c_size_t()
                    if kernel32.ReadProcessMemory(self.handle, ctypes.c_void_p(base), buf, mbi.RegionSize, ctypes.byref(read)):
                        raw = buf.raw[: read.value]
                        idx = 0
                        while True:
                            pos = raw.find(s0_bytes, idx)
                            if pos == -1:
                                break
                            cand = pos - s0_off
                            if cand >= 0 and cand + 0x10000 <= len(raw):
                                ok = True
                                for off, sb in self.sigs[1:]:
                                    if raw[cand + off : cand + off + len(sb)] != sb:
                                        ok = False
                                        break
                                if ok:
                                    self.ram_base = base + cand
                                    return True
                            idx = pos + 1
            next_addr = base + mbi.RegionSize
            if next_addr <= addr or next_addr >= 0x7FFFFFFF0000:
                break
            addr = next_addr
        return False

    def read_ram(self):
        buf = ctypes.create_string_buffer(0x10000)
        read = ctypes.c_size_t()
        kernel32.ReadProcessMemory(self.handle, ctypes.c_void_p(self.ram_base), buf, 0x10000, ctypes.byref(read))
        return buf.raw

    def close(self):
        kernel32.CloseHandle(self.handle)
