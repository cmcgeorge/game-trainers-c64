import subprocess
import time
import socket
import struct
import ctypes
from ctypes import wintypes
import os
import shutil
import sys

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
ROOT_DIR = os.path.dirname(SCRIPT_DIR)
sys.path.insert(0, SCRIPT_DIR)
from c64_reader import C64Reader
from vice_mon import ViceMonitor

user32 = ctypes.windll.user32
gdi32 = ctypes.windll.gdi32
PW_RENDERFULLCONTENT = 0x00000002

class RECT(ctypes.Structure):
    _fields_ = [("left", ctypes.c_long), ("top", ctypes.c_long), ("right", ctypes.c_long), ("bottom", ctypes.c_long)]

class BITMAPINFOHEADER(ctypes.Structure):
    _fields_ = [
        ("biSize", wintypes.DWORD),
        ("biWidth", ctypes.c_long),
        ("biHeight", ctypes.c_long),
        ("biPlanes", wintypes.WORD),
        ("biBitCount", wintypes.WORD),
        ("biCompression", wintypes.DWORD),
        ("biSizeImage", wintypes.DWORD),
        ("biXPelsPerMeter", ctypes.c_long),
        ("biYPelsPerMeter", ctypes.c_long),
        ("biClrUsed", wintypes.DWORD),
        ("biClrImportant", wintypes.DWORD),
    ]

VK_NUMPAD0 = 0x60 # Fire
VK_NUMPAD2 = 0x62 # Down
VK_NUMPAD4 = 0x64 # Left
VK_NUMPAD6 = 0x66 # Right
VK_NUMPAD8 = 0x68 # Up
VK_NUMPAD1 = 0x61 # Down-Left
VK_NUMPAD3 = 0x63 # Down-Right
VK_NUMPAD7 = 0x67 # Up-Left
VK_NUMPAD9 = 0x69 # Up-Right
VK_G = 0x20       # Space key ($20): toggles Kick ($0565==0) / Punch ($0565==$FF) at $B63F -> $B69F -> $B679!


MAPVK_VK_TO_VSC = 0
WM_KEYDOWN = 0x0100
WM_KEYUP = 0x0101

def make_lparam(vk, is_up=False):
    scan = user32.MapVirtualKeyW(vk, MAPVK_VK_TO_VSC)
    lparam = 1 | (scan << 16)
    if is_up:
        lparam |= (1 << 30) | (1 << 31)
    return lparam

def find_vice_hwnd(pid):
    result = []
    WNDENUMPROC = ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)
    def cb(hwnd, lparam):
        if user32.IsWindowVisible(hwnd):
            p = wintypes.DWORD()
            user32.GetWindowThreadProcessId(hwnd, ctypes.byref(p))
            if p.value == pid:
                length = user32.GetWindowTextLengthW(hwnd)
                buf = ctypes.create_unicode_buffer(length + 1)
                user32.GetWindowTextW(hwnd, buf, length + 1)
                if "VICE" in buf.value:
                    result.append(hwnd)
        return True
    user32.EnumWindows(WNDENUMPROC(cb), 0)
    return result[0] if result else None

def mon_cmd(port, cmd_type, payload=b""):
    for attempt in range(20):
        try:
            s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            s.settimeout(5.0)
            s.connect(("127.0.0.1", port))
            break
        except OSError:
            s.close()
            time.sleep(0.3)
    else:
        raise RuntimeError("Could not connect to VICE binary monitor")
    req = struct.pack("<BBIBI", 0x02, 0x02, len(payload), cmd_type, 1) + payload
    s.sendall(req)
    resp = b""
    while True:
        chunk = s.recv(4096)
        if not chunk:
            break
        resp += chunk
        if len(resp) >= 12:
            body_len = struct.unpack_from("<I", resp, 2)[0]
            req_id = struct.unpack_from("<I", resp, 8)[0]
            if req_id == 1 and len(resp) >= 12 + body_len:
                break
    s.close()

def set_resource_int(port, name, val):
    nb = name.encode("ascii")
    payload = struct.pack("<BB", 1, len(nb)) + nb + struct.pack("<BI", 4, val)
    mon_cmd(port, 0x52, payload)

def main():
    subprocess.run(["taskkill", "/F", "/IM", "x64sc.exe"], capture_output=True)
    time.sleep(0.5)
    vice_exe = os.path.join(ROOT_DIR, ".tools", "vice", "GTK3VICE-3.10-win64", "bin", "x64sc.exe")
    snap = os.path.join(ROOT_DIR, ".data", "kfm_play.vsf")
    wav_path = os.path.join(ROOT_DIR, ".docs", "kfm_audio.wav")
    raw_path = os.path.join(ROOT_DIR, ".docs", "kfm_video.raw")
    mp4_path = os.path.join(ROOT_DIR, "KungFuMaster_Playthrough.mp4")
    ffmpeg_exe = shutil.which("ffmpeg") or r"C:\Users\User\AppData\Local\Microsoft\WinGet\Links\ffmpeg.exe"
    for p in (wav_path, raw_path):
        if os.path.exists(p):
            os.remove(p)

    port = 6502
    proc = subprocess.Popen([
        vice_exe,
        "-default",
        "-binarymonitor",
        "-binarymonitoraddress", f"ip4://127.0.0.1:{port}",
    ])
    try:
        time.sleep(2.5)
        m = ViceMonitor(port=port)
        nb = snap.encode("ascii")
        m.send_cmd(0x42, struct.pack("<B", len(nb)) + nb)
        m.resume()
        m.close()
        time.sleep(0.2)
        m.set_resource("JoyDevice1", 1)
        m.set_resource("JoyDevice2", 1)
        m.set_resource("Speed", 100)
        m.set_resource("Sound", 1)
        m.set_resource("SoundRecordDeviceArg", wav_path)
        m.set_resource("SoundRecordDeviceName", "wav")
        m.close()
        time.sleep(0.2)

        hwnd = find_vice_hwnd(proc.pid)
        user32.ShowWindow(hwnd, 9) # SW_RESTORE
        user32.SetForegroundWindow(hwnd)
        rc = RECT()
        user32.GetWindowRect(hwnd, ctypes.byref(rc))
        win_w, win_h = rc.right - rc.left, rc.bottom - rc.top
        win_w2, win_h2 = win_w & ~1, win_h & ~1
        hdc_win = user32.GetWindowDC(hwnd)
        hdc_mem = gdi32.CreateCompatibleDC(hdc_win)
        hbmp = gdi32.CreateCompatibleBitmap(hdc_win, win_w, win_h)
        old_bmp = gdi32.SelectObject(hdc_mem, hbmp)
        bmi = BITMAPINFOHEADER()
        bmi.biSize = ctypes.sizeof(BITMAPINFOHEADER)
        bmi.biWidth = win_w
        bmi.biHeight = -win_h
        bmi.biPlanes = 1
        bmi.biBitCount = 32
        bmi.biCompression = 0
        frame_buf = ctypes.create_string_buffer(win_w * win_h * 4)
        f_raw = open(raw_path, "wb")
        frame_count = 0

        def capture_frame():
            nonlocal frame_count
            user32.PrintWindow(hwnd, hdc_mem, PW_RENDERFULLCONTENT)
            gdi32.GetDIBits(hdc_mem, hbmp, 0, win_h, frame_buf, ctypes.byref(bmi), 0)
            f_raw.write(frame_buf.raw)
            frame_count += 1

        reader = C64Reader(proc.pid)
        assert reader.find_ram(), "Could not locate C64 RAM"
        print(f"Found HWND={hwnd:#x} ({win_w}x{win_h}), RAM base={reader.ram_base:#x}", flush=True)

        pressed = set()
        def sync_keys(desired):
            for k in list(pressed - desired):
                user32.PostMessageW(hwnd, WM_KEYUP, k, make_lparam(k, True))
                pressed.remove(k)
            for k in list(desired - pressed):
                user32.PostMessageW(hwnd, WM_KEYDOWN, k, make_lparam(k, False))
                pressed.add(k)

        t_start = time.perf_counter()
        fire_phase = 0
        mr_x_alt = 0
        reached_floor5 = False
        for step in range(45000):
            if step % 3 == 0:
                capture_frame()
            if user32.GetForegroundWindow() != hwnd:
                user32.ShowWindow(hwnd, 9)
                user32.SetForegroundWindow(hwnd)
            ram = reader.read_ram()
            mode = ram[0x0562]
            floor_num = ram[0x0542]
            if floor_num == 5:
                reached_floor5 = True
            elif reached_floor5 and floor_num == 1 and mode == 3 and ram[0x0551] != 0xFF:
                sc = f"{ram[0x052F]:02X}{ram[0x052E]:02X}{ram[0x052D]:02X}"
                print(f"ALL 5 FLOORS CLEARED! step={step} HP={ram[0x0545]} L={ram[0x0551]} Sc={sc}", flush=True)
                break
            elif reached_floor5 and ram[0x0551] == 0xFF:
                print(f"GAME OVER on Floor 5 at step={step}", flush=True)
                break
            elif ram[0x0551] == 0xFF:
                print(f"GAME OVER on Floor {floor_num} at step={step}", flush=True)
                break
            hp = ram[0x0545]
            lives = ram[0x0551]
            tx = ram[0x0038]
            ty = ram[0x003E]
            t_state = ram[0x0502]
            t_atk = ram[0x0503]
            t_face = ram[0x0504] # 0 = left, 1 = right
            t_vx = ram[0x0044]
            if t_vx >= 128: t_vx -= 256
            joy_dir = ram[0x0410]
            scroll_hi = ram[0x04FF]
            grab_cnt = ram[0x0527]
            t_pc = ram[0x041C] | (ram[0x0422] << 8)
            atk_active = 1 if (ram[0x986D] != 0 or t_pc in (0x983C, 0x9759, 0x976B, 0x976F, 0x9787)) else 0
            boss_slot = ram[0x0554]
            joy_fire = ram[0x0412]
            t_50 = ram[0x0050]

            if mode != 3:
                if mode == 0:
                    # Paused ($B471 -> $B5EC): press G (or Space) with NO joystick keys to unpause!
                    sync_keys({VK_G} if (step // 4) % 2 == 0 else set())
                else:
                    sync_keys({VK_NUMPAD0} if (step // 4) % 2 == 0 else set())
                rem = t_start + (step + 1) * 0.015 - time.perf_counter()
                if rem > 0:
                    time.sleep(rem)
                continue

            if ram[0x040C] == 0 and ram[0x040D] == 0:
                sync_keys(set())
                rem = t_start + (step + 1) * 0.015 - time.perf_counter()
                if rem > 0:
                    time.sleep(rem)
                continue

            # State-driven fire helper:
            def apply_fire(dset, want_attack):
                if atk_active != 0:
                    dset.add(VK_NUMPAD0)
                elif want_attack and joy_fire == 0:
                    dset.add(VK_NUMPAD0)
                return dset

            adv_face = 0 if (floor_num % 2 == 1) else 1
            ret_face = 1 - adv_face
            adv_dir = VK_NUMPAD4 if adv_face == 0 else VK_NUMPAD6
            ret_dir = VK_NUMPAD6 if adv_face == 0 else VK_NUMPAD4
            adv_crouch = VK_NUMPAD2 if t_face == adv_face else (VK_NUMPAD1 if adv_face == 0 else VK_NUMPAD3)
            ret_crouch = VK_NUMPAD2 if t_face == ret_face else (VK_NUMPAD3 if adv_face == 0 else VK_NUMPAD1)

            ents = []
            for slot in range(1, 6):
                et = ram[0x050D + slot]
                if et != 0:
                    ex = ram[0x0038 + slot]
                    ey = ram[0x003E + slot]
                    ehp = ram[0x0545 + slot]
                    eface = ram[0x0504 + slot]
                    evx = ram[0x0044 + slot]
                    if evx >= 128: evx -= 256
                    emk = ram[0x054B + slot]
                    e15 = ram[0x0515 + slot]
                    e1d = ram[0x051D + slot]
                    epc = ram[0x041C + slot] | (ram[0x0422 + slot] << 8)
                    etmr = ram[0x0428 + slot]
                    dx = ex - tx # >0 means entity is to the RIGHT of Thomas
                    ents.append((slot, et, ex, ey, ehp, dx, eface, evx, emk, e15, e1d, epc, etmr))

            desired = set()
            want_attack = False

            if grab_cnt > 0:
                d = VK_NUMPAD4 if (step // 4) % 2 == 0 else VK_NUMPAD6
                desired.add(d)
            elif t_state == 2:
                # Currently jumping ($0502 == 2):
                # Do NOT jump-kick over snakes or active projectiles ($03, $07, $0B, $0F, $15):
                # $976F sets $0428 = $1A (26 ticks), stalling Thomas in mid-air at projectile/snake height!
                combat_ents = [
                    e for e in ents
                    if e[1] not in (0x03, 0x06, 0x07, 0x08, 0x0B, 0x0C, 0x0E, 0x0F, 0x10, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17)
                    and not (e[1] == 0x05 and e[0] != boss_slot)
                ]
                has_hazard_under = any(e[1] in (0x03, 0x07, 0x0B, 0x0E, 0x0F, 0x15, 0x16, 0x17) and abs(e[5]) <= 48 for e in ents)
                nearest = min(combat_ents, key=lambda e: abs(e[5])) if (combat_ents and not has_hazard_under) else None
                if nearest is not None and abs(nearest[5]) <= 24 and t_50 in (1, 2):
                    if nearest[1] == 0x11 and ram[0x0565] != 0:
                        if (step // 4) % 2 == 0:
                            desired.add(VK_G)
                    elif nearest[1] == 0x11 and ((nearest[8] & ram[0xA30C] & 0x10) == 0 or (nearest[5] < 0 and t_face != 0) or (nearest[5] > 0 and t_face != 1)):
                        pass
                    else:
                        want_attack = True
            else:
                must_crouch = False
                must_jump = False
                avoid_dir = None
                club_active = any(e[1] == 0x06 and e[10] != 0 and -7 <= e[5] <= 32 for e in ents)
                dragon_overhead = any(e[1] in (0x08, 0x14) and -10 <= e[5] <= 24 for e in ents)

                for (slot, et, ex, ey, ehp, dx, eface, evx, emk, e15, e1d, epc, etmr) in ents:
                    adx = abs(dx)
                    # Thrown Knife ($03):
                    # $1905 counts down e1d ($051D,X = 15..0); $195D flies at speed 47 and calls $A942 every 3 ticks!
                    if et == 0x03:
                        approaching = (dx < 0 and evx > 0) or (dx > 0 and evx < 0) or (epc == 0x1905)
                        launched = (epc == 0x195D or e1d <= 6)
                        if approaching and launched and adx <= 54:
                            if ey < 0xC7:
                                if adx <= 34:
                                    must_crouch = True
                            else:
                                # Low knife ($3E == $CF):
                                # Never walk backward (avoid_dir) before jumping: a moving jump ($44 != 0) away from the knife
                                # travels in the SAME direction as the knife, keeping Thomas inside the knife's path!
                                # Instead, when the knife is at 10 <= adx <= 34, stop horizontal velocity ($44 = 0 via 1 tick of crouch when adx > 16)
                                # and then jump straight up ($44 == 0)!
                                if 10 <= adx <= 34 and not dragon_overhead and not any(e[1] in (0x09, 0x10) and abs(e[5]) <= 16 for e in ents):
                                    if t_vx != 0:
                                        must_crouch = True
                                    else:
                                        must_jump = True
                    # Club ($06 on Floor 2, e1d != 0):
                    elif et == 0x06:
                        if e1d != 0:
                            # Swinging club on Floor 2: crouch protects completely ($A44B checks $0502 == 3).
                            # Note: if dx < -7, the club is already behind Thomas ($A48A only hits |dx| <= 5)!
                            if -7 <= dx <= 28:
                                must_crouch = True
                        else:
                            if adx <= 46:
                                if ey >= 0xC8:
                                    if adx <= 30 and not dragon_overhead:
                                        must_jump = True
                                else:
                                    must_crouch = True
                    # Boomerang ($0B on Floor 2):
                    elif et == 0x0B:
                        # Only react once launched ($A970 / $A9DF / $AA2A), or within 12 ticks of launch ($A8D7 and etmr <= 12)!
                        launched = (epc != 0xA8D7 or etmr <= 12)
                        if launched and adx <= 38:
                            # e15 == 2 means low boomerang ($D6) OR curving from low ($D6 -> $C1);
                            # e15 == 1 means high boomerang ($C1) OR curving from high ($C1 -> $D6).
                            if ey < 0xC7 and (e15 != 1 or epc == 0xA970):
                                must_crouch = True
                            else:
                                if adx <= 28 and not dragon_overhead:
                                    must_jump = True
                    # Falling Ball ($05 when slot != boss_slot):
                    elif et == 0x05 and slot != boss_slot:
                        if epc == 0xA679:
                            # Ball falls 2 px/tick and hits Thomas if ey >= $AE and |dx| <= 7.
                            # Only step back when ey >= $A4 and -4 <= dx <= 11 so Thomas walks cleanly past higher balls!
                            if ey >= 0xA4 and -4 <= dx <= 11:
                                avoid_dir = VK_NUMPAD4
                        elif (epc == 0xA385 and etmr <= 6 and 16 <= dx <= 38) or (epc == 0xA3D0 and etmr <= 12 and 16 <= dx <= 38):
                            # About to spawn swinging club at ex - 27 (hits [ex - 32, ex - 22]): only when ball is to the RIGHT of Thomas (dx > 0)!
                            must_crouch = True
                    elif et == 0x07:
                        if epc == 0xA546:
                            # Slithering snake on the floor ($3E == $DB): jump over it when approaching from either side!
                            approaching = (dx > 0 and evx < 0) or (dx < 0 and evx > 0)
                            dragon_direct = any(
                                (e[1] in (0x08, 0x14) and -6 <= e[5] <= 32 and (e[11] == 0xA679 or e[10] <= 24))
                                or (e[1] in (0x05, 0x07) and e[11] == 0xA679 and e[3] >= 0x98 and -4 <= e[5] <= 32)
                                for e in ents
                            )
                            if approaching and 4 <= adx <= 22 and not club_active and not dragon_direct:
                                must_jump = True
                        elif epc == 0xA516:
                            # Snake emerging from jar ($A516, 15 ticks): if right next to Thomas (0 <= dx <= 16), jump over it early before it starts slithering!
                            dragon_direct = any(
                                (e[1] in (0x08, 0x14) and -6 <= e[5] <= 32 and (e[11] == 0xA679 or e[10] <= 24))
                                or (e[1] in (0x05, 0x07) and e[11] == 0xA679 and e[3] >= 0x98 and -4 <= e[5] <= 32)
                                for e in ents if e[0] != slot
                            )
                            if 0 <= dx <= 16 and etmr <= 12 and not club_active and not dragon_direct:
                                must_jump = True
                        elif epc == 0xA679:
                            # Falling snake jar ($3E -> $C2 hits Thomas for 10 dmg if |dx| <= 5!):
                            if ey >= 0xA4 and -4 <= dx <= 11:
                                avoid_dir = VK_NUMPAD4
                    elif et in (0x08, 0x14):
                        # Dragon ball / segments ($08, $14):
                        # Once hanging at $3E == $B8 ($A58A), its bottom is $C0 < Thomas's standing top $C2,
                        # so Thomas can walk right underneath it at full speed without stopping!
                        if epc == 0xA679 and ey >= 0xA4 and -4 <= dx <= 11:
                            avoid_dir = VK_NUMPAD4
                        elif epc == 0xA58A and e1d <= 22 and -8 <= dx <= 12:
                            # Dragon is about to burst into $13 orbs ($A647 spawns center orb at dx == 0): step back!
                            avoid_dir = VK_NUMPAD4
                        elif epc == 0xA647 and -14 <= dx <= 16:
                            # Dragon is bursting into $13 orbs ($3E: $C4 -> $FF): step back or jump over the center orb ($44 == 0)!
                            if -6 <= dx <= 8:
                                avoid_dir = VK_NUMPAD4
                            elif abs(dx) <= 8:
                                must_jump = True
                    elif et == 0x13:
                        # Bursting Dragon orbs ($13):
                        # $A647 spawns 3 orbs at $3E = $C4 with $4A = +3 (falling through $C4..$FF, NOT dodgeable by crouching!).
                        # Check if any orb is on a collision course with Thomas:
                        if e15 == 2 and -4 <= dx <= 6 and ey >= 0xB8:
                            avoid_dir = VK_NUMPAD4
                        elif ((e15 == 0 and 0 <= dx <= 16) or (e15 == 1 and -16 <= dx <= 0)) and 0xBC <= ey <= 0xD6:
                            must_jump = True
                    elif et == 0x15:
                        # Floor 4 Magician projectile ($15):
                        # $2B60 ($D2), $2BCC ($D1), $2C31 ($D1), $2CD8 ($D2) all have $3E in $D1..$D2 and $A7C1 = $00!
                        # Crouching Thomas has top $3E - $04 = $D3 - 2 = $D1, so ALL $15 projectiles hit crouching Thomas ($A736) and MUST be jumped over!
                        # CRITICAL: Always stop horizontal velocity ($44 = 0 via 1 tick of crouch) BEFORE jumping over $15!
                        # And NEVER jump for a $2BCC orb that is behind Thomas moving away (e.g. spawned by the Double $16 behind Thomas)!
                        approaching = (dx < 0 and evx > 0) or (dx > 0 and evx < 0) or (epc != 0x2BCC and adx <= 18)
                        jump_dist = 20 if epc == 0x2BCC else 28
                        if approaching and adx <= (jump_dist + 6):
                            if t_vx != 0:
                                must_crouch = True
                            elif adx <= jump_dist:
                                must_jump = True
                    elif et == 0x0F:
                        # Floor 4 Magician Fireball ($0F): crouch under high, jump over low
                        if adx <= 40:
                            if ey < 0xC8:
                                must_crouch = True
                            elif adx <= 26:
                                if t_vx != 0:
                                    must_crouch = True
                                else:
                                    must_jump = True
                    elif et == 0x0D:
                        # Floor 4 Poisonous Moth ($0D):
                        # When Thomas is crouching ($0502 == 3), $3E stays $D3 and $04 = $02 ($3E - $04 = $D1), while Moth $A7B7 = 2.
                        # So a Moth collides with crouching Thomas iff $3E,X + 2 >= $D1 ($3E,X >= $CF), whereas $3E,X <= $CE flies harmlessly overhead!
                        approaching = (dx < 0 and evx > 0) or (dx > 0 and evx < 0)
                        if epc == 0xA089 and (approaching or adx <= 12) and adx <= 24:
                            if ey <= 0xCE:
                                must_crouch = True

                # Only target actual combat enemies!
                def is_combat_enemy(e):
                    et_ = e[1]
                    if et_ in (0x03, 0x06, 0x0B, 0x0F, 0x10, 0x12, 0x14, 0x15, 0x17):
                        return False
                    if et_ in (0x0E, 0x16):
                        # Target Black Magician ($0E) or Double ($16) whenever present!
                        return True
                    if et_ == 0x0D:
                        # Target Moths when $3E >= $CF (hits crouching Thomas!) and approaching or within 22px!
                        approaching = (e[5] < 0 and e[7] > 0) or (e[5] > 0 and e[7] < 0)
                        return e[11] == 0xA089 and e[3] >= 0xCF and ((approaching and abs(e[5]) <= 24) or abs(e[5]) <= 20)
                    if et_ in (0x07, 0x08, 0x13):
                        return False
                    if et_ == 0x05 and e[0] != boss_slot:
                        return False
                    return True

                combat_ents = [e for e in ents if is_combat_enemy(e)]
                # Prioritize enemies in front of Thomas or very close behind (< 36px) so he doesn't chase stragglers across the whole screen!
                relevant_ents = [
                    e for e in combat_ents
                    if e[0] == boss_slot
                    or e[1] in (0x0E, 0x16)
                    or abs(e[5]) <= 36
                    or ((e[5] < 0) if adv_face == 0 else (e[5] > 0))
                    or (boss_slot != 0xFF and ram[0x0556] != 0)
                ]
                boss_ents = [e for e in relevant_ents if e[0] == boss_slot and abs(e[5]) <= 28]
                if boss_ents and not any(e[0] != boss_slot and abs(e[5]) <= (18 if abs(boss_ents[0][5]) <= 15 else 34) and ((e[5] < 0 and e[7] > 0) or (e[5] > 0 and e[7] < 0)) for e in relevant_ents):
                    nearest = boss_ents[0]
                elif boss_ents and boss_ents[0][1] in (0x0A, 0x0C) and abs(boss_ents[0][5]) <= 22:
                    nearest = boss_ents[0]
                else:
                    nearest = min(relevant_ents, key=lambda e: abs(e[5])) if relevant_ents else None

                # Toggle punch/kick mode ($0565) with Space ($20) ONLY when no joystick directions or fire are pressed ($B471 ignores keyboard when $DC00 != $FF)!
                # Notice $B572 requires 2 consecutive frames of the same keycode to set $0561 = $FF ($0418 == A and $041A != A)!
                want_punch_mode = False
                want_kick_mode = False
                if any(e[1] == 0x0D and e[11] == 0xA089 and e[3] >= 0xCF and ((e[5] < 0 and e[7] > 0) or (e[5] > 0 and e[7] < 0) or abs(e[5]) <= 20) and abs(e[5]) <= 24 for e in ents):
                    if any(e[1] == 0x0D and e[11] == 0xA089 and 0xD3 <= e[3] <= 0xDA and ((e[5] < 0 and e[7] > 0) or (e[5] > 0 and e[7] < 0) or abs(e[5]) <= 20) and abs(e[5]) <= 24 for e in ents):
                        want_punch_mode = True
                    else:
                        want_kick_mode = True
                elif any(e[1] in (0x0E, 0x16, 0x17) for e in ents) and (nearest is None or nearest[1] in (0x0E, 0x16, 0x17) or abs(nearest[5]) > 20):
                    want_punch_mode = True
                elif any(e[1] == 0x0D for e in ents):
                    want_kick_mode = True
                elif nearest is not None and nearest[1] == 0x11 and nearest[0] == boss_slot:
                    rem_bits = ram[0xA30C]
                    allowed = nearest[8] & rem_bits
                    epc_mrx = nearest[11]
                    if (allowed & 0x04) != 0:
                        want_kick_mode = True
                    elif (allowed & 0x01) != 0 and not must_crouch:
                        want_kick_mode = True
                    elif (allowed & 0x10) != 0 and not must_crouch:
                        want_kick_mode = True
                    elif (allowed & 0x08) != 0 and epc_mrx in (0xA1EF, 0xA2DD):
                        want_punch_mode = True
                    elif (allowed & 0x02) != 0 and epc_mrx in (0xA247, 0xA24D, 0xA2DD) and not must_crouch:
                        want_punch_mode = True
                    else:
                        want_kick_mode = True
                else:
                    want_kick_mode = True

                need_g_toggle = (want_punch_mode and ram[0x0565] == 0) or (want_kick_mode and ram[0x0565] != 0)
                space_key = VK_G if ram[0x041A] != 0x20 else None

                if must_jump:
                    if (joy_dir & 0x01) == 0:
                        desired.add(VK_NUMPAD8)
                elif must_crouch and need_g_toggle and (nearest is None or abs(nearest[5]) > 14):
                    desired.add(VK_NUMPAD2)
                elif need_g_toggle and (nearest is None or abs(nearest[5]) > 14):
                    if space_key is not None:
                        desired.add(space_key)
                elif avoid_dir is not None and not must_crouch and (nearest is None or abs(nearest[5]) > 18 or any(e[1] == 0x03 and 28 < abs(e[5]) <= 54 for e in ents) or (floor_num == 2 and any(e[1] == 0x08 and 0 < e[5] <= 26 for e in ents))):
                    desired.add(avoid_dir)
                elif nearest is not None:
                    slot, et, ex, ey, ehp, dx, eface, evx, emk, e15, e1d, epc, etmr = nearest
                    adx = abs(dx)
                    need_face = 0 if dx < 0 else 1
                    enemy_dir = VK_NUMPAD4 if dx < 0 else VK_NUMPAD6
                    enemy_crouch = VK_NUMPAD2 if t_face == need_face else (VK_NUMPAD1 if dx < 0 else VK_NUMPAD3)
                    away_dir = VK_NUMPAD6 if dx < 0 else VK_NUMPAD4
                    away_crouch = VK_NUMPAD2 if t_face != need_face else (VK_NUMPAD3 if dx < 0 else VK_NUMPAD1)

                    if et == 0x04 and slot == boss_slot:
                        # Floor 1 Boss (Stick Fighter):
                        # Stop starting crouch kicks when $9CE2 timer <= 7 so Thomas isn't locked in crouch-kick recovery when $9DAC/$9DE3 swings!
                        in_swing = (epc in (0x9DAC, 0x9DE3) and etmr <= 9) or (epc == 0x9CE2 and etmr <= 5)
                        pre_swing = (epc == 0x9CE2 and etmr <= 8)
                        if in_swing and adx <= 26:
                            if t_face != need_face:
                                desired.add(enemy_dir)
                            else:
                                desired.add(VK_NUMPAD8)
                        elif pre_swing and adx <= 26:
                            if t_face != need_face:
                                desired.add(enemy_dir)
                        elif adx < 10:
                            desired.add(away_dir)
                        elif t_face != need_face:
                            desired.add(enemy_dir)
                        elif adx > 18:
                            desired.add(enemy_dir)
                        else:
                            desired.add(VK_NUMPAD2)
                            want_attack = True
                    elif et == 0x05 and slot == boss_slot:
                        # Floor 2 Boss (Boomerang Thrower $05):
                        if adx < 10:
                            desired.add(away_dir)
                        elif t_face != need_face:
                            desired.add(enemy_crouch if must_crouch else enemy_dir)
                        elif adx > 18:
                            desired.add(enemy_crouch if must_crouch else enemy_dir)
                        else:
                            desired.add(VK_NUMPAD2)
                            want_attack = True
                    elif et in (0x0A, 0x0C):
                        # Giant ($0A Floor 3 Boss, or $0C Floor 3/4/5 Giant enemy):
                        # $9E2E walks until |dx| <= 17, then $9E75 (20 ticks) -> $9E63 (6 ticks) -> $9F2D (high punch, 19px) or $9F62 (low kick, 15px, unblockable)!
                        in_giant_atk = epc in (0x9E63, 0x9E8A, 0x9ED0, 0x9EF2, 0x9D09, 0x9D4F, 0x9D71, 0x9F2D, 0x9F62, 0x9DAC, 0x9DE3) or (epc == 0x9E75 and etmr <= 16)
                        if in_giant_atk and adx <= 24:
                            desired.add(away_dir)
                        elif adx < 12:
                            desired.add(away_dir)
                        elif t_face != need_face:
                            desired.add(enemy_crouch if must_crouch else enemy_dir)
                        elif adx > 18:
                            if not in_giant_atk:
                                desired.add(enemy_crouch if must_crouch else enemy_dir)
                        else:
                            desired.add(VK_NUMPAD2)
                            want_attack = True
                    elif et == 0x0E or et == 0x16 or et == 0x17:
                        # Floor 4 Boss (Black Magician $0E), Double ($16), or split torso ($17):
                        # $98E4..$9970: hitting $0E/$16/$17 with standing/jump attacks ($054B & $13) splits him into $17+$10 and returns A=0 (0 damage)!
                        # Hitting $0E/$16/$17 directly with crouch punch ($054B == $08, when $0565 != 0) branches to $9969 -> LDA #$01 -> $B125 (1 boss damage per hit)!
                        if ram[0x0565] == 0:
                            if space_key is not None:
                                desired.add(space_key)
                        elif adx < 6:
                            desired.add(away_crouch if must_crouch else away_dir)
                        elif t_face != need_face:
                            desired.add(enemy_crouch if must_crouch else enemy_dir)
                        elif adx > 13:
                            desired.add(VK_NUMPAD2 if must_crouch else enemy_dir)
                        else:
                            desired.add(VK_NUMPAD2)
                            if t_state == 3:
                                want_attack = True
                    elif et == 0x11 and slot == boss_slot:
                        # Floor 5 Boss (Mr. X $11):
                        # $A17C: walks toward Thomas until |dx| <= 14 ($97E2 LDY #$0E), then calls $A259!
                        # $A259 sets $A17A = 0..3, $051D,X = 17, and loads script $4E/$4F/$50 which runs 10 ticks of windup
                        # before calling $A288, which waits until $051D,X == 0 (another 8 ticks, total 18 ticks!) and then calls $A28D!
                        # $A28D attacks at reach 21 ($A17A=0,3, low kick, dodged by JUMPING), 17 ($A17A=1, high punch, dodged by CROUCHING),
                        # or 20 ($A17A=2, high kick, dodged by CROUCHING)!
                        # And during $A17C/$A212, if Thomas attacks at |dx| <= 14 ($97E2 LDY #$0E), Mr. X blocks ($A1BD)!
                        # Whereas during $A288 (18 ticks of windup!) or $A2DD (17 ticks of recovery!) or at 15 <= |dx| <= 18,
                        # Mr. X CANNOT block ($A1BD is never called from $A288 or $A2DD)!
                        rem_bits = ram[0xA30C]
                        allowed = emk & rem_bits
                        mrx_atk_idx = ram[0xA17A]
                        mrx_strike_soon = (epc == 0xA288)
                        need_bait_0c = False
                        need_bait_33 = False
                        if (allowed & 0x04) != 0:
                            want_punch = False
                            use_crouch = True
                            max_reach = 18
                        elif (allowed & 0x01) != 0 and not must_crouch:
                            want_punch = False
                            use_crouch = False
                            max_reach = 16
                        elif (allowed & 0x10) != 0 and not must_crouch:
                            want_punch = False
                            use_crouch = False
                            max_reach = 18
                        elif (allowed & 0x08) != 0:
                            if epc in (0xA1EF, 0xA2DD):
                                want_punch = True
                                use_crouch = True
                                max_reach = 13
                            else:
                                # Bait Mr. X into script $49 ($A1EF, mk=$0C, 13 ticks of zero-AI crouch-block)
                                # by throwing a standing kick ($01, want_punch=False) at adx <= 14
                                # so we immediately trigger $A1BD without wasting frames toggling $0565!
                                want_punch = False
                                use_crouch = False
                                max_reach = 14
                                need_bait_0c = True
                        elif (allowed & 0x02) != 0 and not must_crouch:
                            if epc in (0xA247, 0xA24D, 0xA2DD):
                                want_punch = True
                                use_crouch = False
                                max_reach = 12
                            else:
                                # Bait Mr. X into script $4A ($A247/$A24D, mk=$33, 11 ticks of zero-AI jump-block)
                                # by throwing a crouch kick ($04, want_punch=False) at adx <= 14
                                # so we immediately trigger $A1BD without wasting frames toggling $0565!
                                want_punch = False
                                use_crouch = True
                                max_reach = 14
                                need_bait_33 = True
                        elif (rem_bits & 0x04) != 0:
                            want_punch = False
                            use_crouch = False
                            max_reach = 14
                            need_bait_0c = True
                        elif (rem_bits & 0x08) != 0:
                            # Bait $A1BD -> $49 ($A1EF, mk=$0C) with standing KICK (want_punch = False, reach 16px)
                            # so we trigger $A1BD at 14px immediately without wasting frames toggling $0565!
                            want_punch = False
                            use_crouch = False
                            max_reach = 14
                            need_bait_0c = True
                        elif (rem_bits & 0x01) != 0 and not must_crouch:
                            want_punch = False
                            use_crouch = True
                            max_reach = 14
                            need_bait_33 = True
                        elif (rem_bits & 0x10) != 0 and not must_crouch:
                            want_punch = False
                            use_crouch = True
                            max_reach = 14
                            need_bait_33 = True
                        elif (rem_bits & 0x02) != 0 and not must_crouch:
                            # Bait $A1BD -> $4A ($A247/$A24D, mk=$33) with crouch KICK (want_punch = False, reach 18px)
                            # so we trigger $A1BD at 14px immediately without wasting frames toggling $0565!
                            want_punch = False
                            use_crouch = True
                            max_reach = 14
                            need_bait_33 = True
                        else:
                            want_punch = False
                            use_crouch = True
                            max_reach = 18

                        if t_state == 2:
                            # Thomas is airborne against Mr. X:
                            # If $50 in (1, 2) and jump kick ($10) is in allowed and we are facing Mr. X at adx <= 18, fire!
                            if t_50 in (1, 2) and (allowed & 0x10) != 0 and ram[0x0565] == 0 and t_face == need_face and adx <= 18:
                                want_attack = True
                        elif mrx_strike_soon and adx <= 22:
                            # Dodge Mr. X's $A28D strike!
                            # $A288 is called on EVERY frame of the windup script ($4E/$4F/$50), so $051D,X (e1d) counts down from 17 to 0 while epc == 0xA288!
                            # High punch ($A17A=1, reach 17) or high kick ($A17A=2, reach 20): crouching dodges 100% and lets us counter-hit!
                            # Low kick ($A17A=0,3, reach 21): step back while e1d > 7, and jump straight up (VK_NUMPAD8) when e1d <= 7 so we are airborne when e1d == 0 ($A28D)!
                            if mrx_atk_idx in (1, 2):
                                desired.add(VK_NUMPAD2)
                                if (allowed & 0x0C) != 0 and not (need_bait_0c or need_bait_33) and t_face == need_face and t_state == 3 and adx <= max_reach and (want_punch == (ram[0x0565] != 0)):
                                    want_attack = True
                            else:
                                if e1d <= 7 and adx <= 21 and not must_crouch:
                                    if t_vx != 0:
                                        desired.add(VK_NUMPAD2)
                                    elif (joy_dir & 0x01) == 0:
                                        desired.add(VK_NUMPAD8)
                                elif adx <= 21:
                                    desired.add(away_dir)
                                elif t_face != need_face:
                                    desired.add(enemy_dir)
                        elif epc in (0xA1EF, 0xA247, 0xA24D, 0xA2DD):
                            # During $A1EF (post-attack/crouch-block wait, mk=$0C) or $A247/$A24D (jump-block, mk=$33), Mr. X does NOT call $A17C/$A1BD!
                            # If current allowed != 0 and we don't need to bait the opposite block state, walk in to max_reach (even <= 13px!) and hit him cleanly!
                            if allowed != 0 and not (need_bait_0c or need_bait_33) and adx >= 8:
                                if want_punch and ram[0x0565] == 0:
                                    if space_key is not None:
                                        desired.add(space_key)
                                elif not want_punch and ram[0x0565] != 0:
                                    if space_key is not None:
                                        desired.add(space_key)
                                elif t_face != need_face:
                                    desired.add(enemy_crouch if use_crouch else enemy_dir)
                                elif adx > max_reach:
                                    desired.add(enemy_crouch if use_crouch else enemy_dir)
                                elif (allowed & 0x10) != 0 and not use_crouch and (allowed & 0x03) == 0:
                                    if t_vx != 0:
                                        desired.add(VK_NUMPAD2)
                                    elif (joy_dir & 0x01) == 0:
                                        desired.add(VK_NUMPAD8)
                                elif use_crouch:
                                    desired.add(VK_NUMPAD2)
                                    if t_state == 3:
                                        want_attack = True
                                else:
                                    if t_state != 3:
                                        want_attack = True
                            elif adx <= 15:
                                desired.add(away_dir)
                            elif t_face != need_face:
                                desired.add(enemy_dir)
                        elif adx <= 14 and not (need_bait_0c or need_bait_33):
                            # CRITICAL: $A17C, $A288 ($A2CD -> JSR $A17C), and $A2DD ($A2ED -> JSR $A17C) ALL execute $A183 (LDY #$0E; JSR $97E2)
                            # and call $A1BD (block) whenever |dx| <= 14!
                            # Keep adx >= 15 whenever max_reach >= 16 ($04, $01, $10) so attacks from 15..18px NEVER trigger $A1BD!
                            # Only step inside adx <= 14 when need_bait_0c or need_bait_33 is True so $A1BD puts Mr. X into $A1EF or $A247!
                            desired.add(away_dir)
                        elif allowed == 0 and not (need_bait_0c or need_bait_33):
                            if adx <= 15:
                                desired.add(away_dir)
                            elif t_face != need_face:
                                desired.add(enemy_dir)
                        elif want_punch and ram[0x0565] == 0:
                            if space_key is not None:
                                desired.add(space_key)
                        elif not want_punch and ram[0x0565] != 0:
                            if space_key is not None:
                                desired.add(space_key)
                        elif t_face != need_face:
                            desired.add(enemy_crouch if use_crouch else enemy_dir)
                        elif adx > max_reach:
                            desired.add(enemy_dir)
                        elif (allowed & 0x10) != 0 and not (need_bait_0c or need_bait_33) and (allowed & 0x05) == 0 and adx <= 18:
                            # $10 (jump kick) is selected: stop for 1 tick if moving, then jump straight up (and fire once $0502 == 2 and $50 in (1, 2))!
                            if t_vx != 0:
                                desired.add(VK_NUMPAD2)
                            elif (joy_dir & 0x01) == 0:
                                desired.add(VK_NUMPAD8)
                        else:
                            # 15 <= adx <= max_reach (outside Mr. X's 14px block range!), or baiting $A1BD at adx <= 14!
                            if use_crouch:
                                desired.add(VK_NUMPAD2)
                                if t_state == 3:
                                    want_attack = True
                            else:
                                if t_state != 3:
                                    want_attack = True
                    else:
                        # Regular enemies (Gripper 0x01, Knife Thrower 0x02/0x03, Tom-Tom 0x09/0x10, Moth 0x0D)
                        if et == 0x0D:
                            # Poisonous Moth ($0D):
                            # $997B computes Y = ($E8 - $3E,X) >> 1 and indexes $9A02,Y!
                            # Exact $9A02 mask table:
                            #   ey >= $DB ($Y = 1..6): $0C or $04 (crouch kick $04 hits!)
                            #   ey in $D3..$DA ($Y = 7..10): $08, $0A, or $0B (crouch punch $08 hits!)
                            #   ey in $C5..$D4 ($Y = 10..17): $0B, $03, or $01 (standing kick $01 hits!)
                            #   ey <= $CE: flies harmlessly over crouching Thomas ($D1 > ey + 2)!
                            if 0xD3 <= ey <= 0xDA:
                                if ram[0x0565] == 0:
                                    if space_key is not None:
                                        desired.add(space_key)
                                elif adx < 6:
                                    desired.add(away_crouch)
                                elif t_face != need_face:
                                    desired.add(enemy_crouch)
                                elif adx > 13:
                                    desired.add(enemy_crouch)
                                else:
                                    desired.add(VK_NUMPAD2)
                                    if t_state == 3:
                                        want_attack = True
                            elif ram[0x0565] != 0:
                                if space_key is not None:
                                    desired.add(space_key)
                            elif ey >= 0xDB:
                                if adx < 6:
                                    desired.add(away_crouch)
                                elif t_face != need_face:
                                    desired.add(enemy_crouch)
                                elif adx > 18:
                                    desired.add(enemy_crouch)
                                else:
                                    desired.add(VK_NUMPAD2)
                                    if t_state == 3:
                                        want_attack = True
                            elif 0xCF <= ey <= 0xD4 and not must_crouch:
                                if adx < 6:
                                    desired.add(away_dir)
                                elif t_face != need_face:
                                    desired.add(enemy_dir)
                                elif adx > 17:
                                    desired.add(enemy_dir)
                                else:
                                    if t_state != 3:
                                        want_attack = True
                            else:
                                if ey >= 0xCF and adx <= 16:
                                    desired.add(away_crouch if must_crouch else away_dir)
                                else:
                                    desired.add(adv_crouch if must_crouch else adv_dir)
                        elif ram[0x0565] != 0 and not any(e[1] in (0x0E, 0x16, 0x17) for e in ents):
                            if space_key is not None:
                                desired.add(space_key)
                        elif et in (0x09, 0x10) and slot != boss_slot:
                            # Tom-Tom ($09/$10):
                            # 1) Never crouch at adx <= 39 ($9B16 checks $27=39 and $0502 == 3 to launch overhead dive $9BC5!).
                            # 2) At $3E == $DB, $997B sets $054B,X = $0C (crouch attacks only)!
                            #    So stay standing until adx <= 18, then crouch-kick ($04) in one fast strike!
                            # 3) If Tom-Tom is already in overhead dive ($9BC5) or air descent ($9C49):
                            #    $997B sets $054B,X = $0B/$03/$01 (standing kick $01 hits!) when $3E < $DB!
                            #    So NEVER crouch when epc in ($9BC5, $9C49) or emk & 0x04 == 0: standing kick ($01) kills him in mid-air!
                            crouch_reach = 13 if ram[0x0565] != 0 else 18
                            stand_reach = 12 if ram[0x0565] != 0 else 16
                            if epc in (0x9BC5, 0x9C49) or (emk & 0x04) == 0:
                                if t_face != need_face:
                                    desired.add(enemy_dir)
                                elif adx > stand_reach:
                                    desired.add(enemy_dir)
                                else:
                                    if t_state != 3:
                                        want_attack = True
                            elif t_face != need_face:
                                desired.add(enemy_dir)
                            elif adx > crouch_reach:
                                desired.add(enemy_dir)
                            else:
                                desired.add(VK_NUMPAD2)
                                if t_state == 3:
                                    want_attack = True
                        else:
                            # Gripper ($01) or Knife Thrower ($02):
                            # Never use crouch direction (enemy_crouch) at adx > crouch_reach because crouch has 0 horizontal velocity!
                            # Notice when $0565 != 0 (punch mode during Black Magician fight), crouch punch reach is 13px and standing punch reach is 12px!
                            crouch_reach = 13 if ram[0x0565] != 0 else 19
                            stand_reach = 12 if ram[0x0565] != 0 else 16
                            need_stand = (((emk & 0x0C) == 0 and (emk & 0x03) != 0) and not must_crouch)
                            if adx <= 32:
                                if t_face != need_face:
                                    desired.add(enemy_crouch if must_crouch else enemy_dir)
                                elif adx > (stand_reach if need_stand else crouch_reach):
                                    desired.add(VK_NUMPAD2 if must_crouch else enemy_dir)
                                else:
                                    if not need_stand:
                                        desired.add(VK_NUMPAD2)
                                        if t_state == 3:
                                            want_attack = True
                                    else:
                                        if t_state != 3:
                                            want_attack = True
                            else:
                                desired.add(VK_NUMPAD2 if must_crouch else adv_dir)
                else:
                    if ram[0x0565] != 0 and (boss_slot == 0xFF or ram[0x0556] == 0):
                        if space_key is not None:
                            desired.add(space_key)
                    else:
                        desired.add(VK_NUMPAD2 if must_crouch else adv_dir)

            if grab_cnt == 0 and not need_g_toggle and VK_G not in desired:
                # Edge-triggered joystick ($8697: CMP $0410) re-triggering:
                # 1) After any standing punch/kick ($983C), velocity $44 is 0 even though $0502 == 1 and $0410 != 0.
                # 2) If Down/Down-Left/Down-Right was pressed while attacking or jumping, $0502 may not be 3 even though $0410 & 2 != 0.
                # 3) If Left or Right is desired while Thomas is still facing the opposite way ($0504 != desired) and $0410 already has that bit, release for 1 step.
                # State-driven fire helper:
                # 1) Hold VK_NUMPAD0 while atk_active != 0 or t_atk != 0 so the falling edge of fire ($86CD -> $88E0) arrives when $0503 == 0 and calls $8981 (STA $054B = 0)!
                # 2) If want_attack is True and $0412 != 0 while atk_active == 0 and t_atk == 0, release fire for 1 step so the rising edge triggers $86CD -> $88E0!
                if VK_G in desired:
                    desired.discard(VK_NUMPAD0)
                elif atk_active != 0 or t_atk != 0:
                    desired.add(VK_NUMPAD0)
                elif want_attack and joy_fire == 0:
                    desired.add(VK_NUMPAD0)

                dir_keys = {VK_NUMPAD1, VK_NUMPAD2, VK_NUMPAD3, VK_NUMPAD4, VK_NUMPAD6, VK_NUMPAD7, VK_NUMPAD8, VK_NUMPAD9}
                crouch_keys = {VK_NUMPAD1, VK_NUMPAD2, VK_NUMPAD3}
                walk_keys = {VK_NUMPAD4, VK_NUMPAD6}
                left_keys = {VK_NUMPAD1, VK_NUMPAD4, VK_NUMPAD7}
                right_keys = {VK_NUMPAD3, VK_NUMPAD6, VK_NUMPAD9}
                if atk_active == 0 and t_atk == 0 and t_state != 2 and VK_NUMPAD0 not in desired:
                    if (desired & crouch_keys) and t_state != 3 and (joy_dir & 0x02) != 0:
                        desired -= dir_keys
                    elif (desired & walk_keys) and not (desired & crouch_keys) and (t_vx == 0 or t_state != 1) and (joy_dir & 0x0C) != 0:
                        desired -= dir_keys
                    elif (desired & left_keys) and (t_face != 0 or t_vx > 0) and (joy_dir & 0x04) != 0:
                        desired -= dir_keys
                    elif (desired & right_keys) and (t_face != 1 or t_vx < 0) and (joy_dir & 0x08) != 0:
                        desired -= dir_keys

            sync_keys(desired)

            if step % 25 == 0:
                sc = f"{ram[0x052F]:02X}{ram[0x052E]:02X}{ram[0x052D]:02X}"
                ent_str = [(e[1], e[5], e[4], f"mk={e[8]:02X}", f"pc={e[11]:04X}:{e[12]:02d}:{e[10]:02d}") for e in ents]
                print(f"step={step:4d} F={floor_num} HP={hp:2d} L={lives} Sc={sc} scr={scroll_hi:02X} tx={tx:02X} vx={t_vx:+d} face={t_face} st={t_state} mrx={ram[0xA30C]:02X}/{ram[0xA17A]} ents={ent_str}", flush=True)


            rem = t_start + (step + 1) * 0.015 - time.perf_counter()
            if rem > 0:
                time.sleep(rem)

        sync_keys(set())
        dt = time.perf_counter() - t_start
        f_raw.close()
        m.set_resource("SoundRecordDeviceName", "")
        m.close()
        time.sleep(0.3)
        gdi32.SelectObject(hdc_mem, old_bmp)
        gdi32.DeleteObject(hbmp)
        gdi32.DeleteDC(hdc_mem)
        user32.ReleaseDC(hwnd, hdc_win)
    finally:
        proc.terminate()
        proc.wait()

    if frame_count > 0 and os.path.exists(wav_path) and os.path.getsize(wav_path) > 0:
        fps = frame_count / dt
        print(f"Muxing {frame_count} frames ({fps:.3f} fps, {dt:.2f}s) + WAV ({os.path.getsize(wav_path)} bytes) -> {mp4_path}", flush=True)
        subprocess.run([
            ffmpeg_exe, "-y",
            "-f", "rawvideo", "-pix_fmt", "bgra", "-s", f"{win_w}x{win_h}", "-r", f"{fps:.4f}", "-i", raw_path,
            "-i", wav_path,
            "-vf", f"crop={win_w2}:{win_h2}:0:0",
            "-c:v", "libx264", "-pix_fmt", "yuv420p", "-preset", "fast", "-crf", "18",
            "-c:a", "aac", "-b:a", "192k", "-shortest",
            mp4_path
        ], check=True)
        if os.path.exists(raw_path):
            os.remove(raw_path)
        if os.path.exists(wav_path):
            os.remove(wav_path)
        print(f"Saved {mp4_path} ({os.path.getsize(mp4_path)} bytes)")

if __name__ == "__main__":
    main()
