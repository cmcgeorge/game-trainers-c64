"""End-to-end live VICE verification harness for Kung-Fu Master, Master of Magic, and The Bard's Tale trainers."""

import os
import shutil
import subprocess
import sys
import time

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
ROOT_DIR = os.path.dirname(SCRIPT_DIR)
sys.path.insert(0, SCRIPT_DIR)

from vice_mon import ViceMonitor
from win_input import VK_SPACE, find_vice_hwnd, post_key

VICE_EXE = os.path.join(ROOT_DIR, ".tools", "vice", "GTK3VICE-3.10-win64", "bin", "x64sc.exe")


def kill_vice():
    subprocess.run(["taskkill", "/F", "/IM", "x64sc.exe"], capture_output=True)
    time.sleep(0.5)


def run_trainer_check(game_code, action=""):
    exe = os.path.join(ROOT_DIR, ".docs", "LiveVerify", "bin", "Release", "net8.0-windows", "LiveVerify.exe")
    cmd = [exe, game_code] + ([action] if action else [])
    res = subprocess.run(cmd, capture_output=True, text=True)
    print(res.stdout.strip())
    if res.returncode != 0:
        print("STDERR:", res.stderr)
        raise RuntimeError(f"Trainer check failed for {game_code} ({action})")


def test_kfm():
    print("\n=== 1. LIVE TEST: Kung-Fu Master ===")
    kill_vice()
    disk = os.path.join(ROOT_DIR, ".game", "KUFU!FAC.D64")
    proc = subprocess.Popen([
        VICE_EXE, "-default", "-autostart-warp", "-warp", "-sounddev", "dummy",
        "-binarymonitor", "-binarymonitoraddress", "ip4://127.0.0.1:6502",
        "-autostart", disk
    ])
    try:
        hwnd = None
        for _ in range(20):
            time.sleep(0.5)
            hwnd = find_vice_hwnd(proc.pid)
            if hwnd:
                break
        time.sleep(5.0)
        post_key(hwnd, VK_SPACE, 0.1)
        time.sleep(10.0)
        post_key(hwnd, VK_SPACE, 0.1)
        time.sleep(4.0)
        m = ViceMonitor()
        m.write_ram(0xB471, b"\x60")
        m.close()
        for k in [0x20, 0x0D, 0x31, 0x0D, 0x0D]:
            m.write_ram(0x041A, bytes([k]))
            m.write_ram(0x0561, b"\xFF")
            m.close()
            time.sleep(0.15)
        m.write_ram(0xB471, b"\xA9")
        m.close()
        time.sleep(0.35)

        ram1 = m.dump_ram()
        m.close()
        t1 = f"{ram1[0x052C]:02X}{ram1[0x052B]:02X}"
        e1 = ram1[0x0545]
        if e1 == 0:
            time.sleep(0.3)
            ram1 = m.dump_ram()
            m.close()
            t1 = f"{ram1[0x052C]:02X}{ram1[0x052B]:02X}"
            e1 = ram1[0x0545]
        time.sleep(0.15)
        ram2 = m.dump_ram()
        m.close()
        t2 = f"{ram2[0x052C]:02X}{ram2[0x052B]:02X}"
        e2 = ram2[0x0545]
        print(f"Control run: timer {t1} -> {t2}, energy {e1} -> {e2}")
        assert t2 < t1, f"Control timer should decrease: {t1} vs {t2}"

        run_trainer_check("kfm", "on")
        run_trainer_check("kfm", "actions")

        time.sleep(0.25)
        ram3 = m.dump_ram()
        m.close()
        t3 = f"{ram3[0x052C]:02X}{ram3[0x052B]:02X}"
        e3 = ram3[0x0545]
        print(f"Patched run: timer={t3}, energy={e3}")
        assert t3 == "2000" and e3 == 36, f"Expected timer=2000 and energy=36, got {t3}, {e3}"

        run_trainer_check("kfm", "off")
    finally:
        proc.terminate()


def test_mom():
    print("\n=== 2. LIVE TEST: Master of Magic ===")
    kill_vice()
    disk = os.path.join(ROOT_DIR, ".game", "Masmagic.d64")
    proc = subprocess.Popen([
        VICE_EXE, "-default", "-autostart-warp", "-warp", "-sounddev", "dummy",
        "-binarymonitor", "-binarymonitoraddress", "ip4://127.0.0.1:6502",
        "-autostart", disk
    ])
    try:
        time.sleep(17.0)
        m = ViceMonitor()
        m.write_ram(0x10DD, bytes([0xEA, 0xEA]))
        time.sleep(3.5)
        m.write_ram(0x0893, bytes([0x4C, 0x48, 0x2C]))
        time.sleep(3.5)
        m.write_ram(0x17E4, bytes([0xEA, 0xEA]))
        time.sleep(4.0)
        m.write_ram(0x0277, bytes([0x4E, 0x4E]))
        m.write_ram(0x00C6, bytes([2]))
        time.sleep(1.5)
        m.write_ram(0x5BF7, bytes([0xEA, 0xEA]))
        m.write_ram(0x5C8C, bytes([0xEA, 0xEA, 0xEA, 0xEA, 0xEA]))
        time.sleep(2.5)
        m.set_resource("Speed", 100)
        m.write_ram(0x5BF7, bytes([0xF0, 0xC1]))
        m.write_ram(0x5C8C, bytes([0xF0, 0xF1, 0x20, 0x29, 0x5E]))
        m.close()

        run_trainer_check("mom", "on")
        run_trainer_check("mom", "actions")
        ram = m.dump_ram()
        m.close()
        assert ram[0x4D89] == 200 and ram[0x4ADA] == 15 and ram[0x3F85] == 0 and ram[0x3FC5] == 0
        run_trainer_check("mom", "off")
    finally:
        proc.terminate()


def test_bt():
    print("\n=== 3. LIVE TEST: The Bard's Tale ===")
    kill_vice()
    bt2 = os.path.join(ROOT_DIR, ".game", "bt-2.d64")
    active_d64 = os.path.join(ROOT_DIR, ".docs", "bt_active.d64")
    shutil.copyfile(bt2, active_d64)
    proc = subprocess.Popen([
        VICE_EXE, "-default", "-autostart-warp", "-sounddev", "dummy",
        "-binarymonitor", "-binarymonitoraddress", "ip4://127.0.0.1:6502",
        "-autostart", f"{active_d64}:bard's tale/3532"
    ])
    try:
        time.sleep(2.0)
        m = ViceMonitor()
        m.set_resource("Speed", 500)
        for _ in range(120):
            time.sleep(0.5)
            ram = m.dump_ram()
            if ram[0x6B58:0x6B68] == bytes.fromhex("B96F96300620886B4C8864A90685D1A5"):
                break
        m.set_resource("Speed", 100)
        bt_play = open(os.path.join(ROOT_DIR, ".data", "bt_play.bin"), "rb").read()
        m.write_ram(0xCB80, bt_play[0xCB80:0xCE80])
        m.close()

        run_trainer_check("bt", "on")
        run_trainer_check("bt", "actions")
        ram = m.dump_ram()
        m.close()
        assert ram[0xCB80 + 0x30] == 0x27 and ram[0xCB80 + 0x31] == 0x0F
        assert ram[0xCB80 + 0x40] == 7 and ram[0xCB80 + 0x43] == 7
        run_trainer_check("bt", "off")
    finally:
        proc.terminate()


if __name__ == "__main__":
    only = sys.argv[1] if len(sys.argv) > 1 else "all"
    if only in ("all", "kfm"):
        test_kfm()
    if only in ("all", "mom"):
        test_mom()
    if only in ("all", "bt"):
        test_bt()
    print("\nALL LIVE VICE TRAINER TESTS PASSED!")
