"""VICE binary monitor client for reading/writing C64 RAM and setting resources."""

import socket
import struct


class ViceMonitor:
    def __init__(self, host="127.0.0.1", port=6502):
        self.host = host
        self.port = port
        self.req_id = 1
        self.s = None
        self.ram_bank = None

    def connect(self):
        if self.s is None:
            self.s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            self.s.settimeout(5.0)
            self.s.connect((self.host, self.port))

    def close(self):
        if self.s is not None:
            try:
                self.s.close()
            except Exception:
                pass
            self.s = None

    def send_cmd(self, cmd_type, body=b""):
        self.connect()
        req_id = self.req_id
        self.req_id += 1
        header = struct.pack("<BBIIB", 0x02, 0x02, len(body), req_id, cmd_type)
        try:
            self.s.sendall(header + body)
            while True:
                resp_hdr = self._recv_exact(12)
                stx, ver, rlen, rtype, err, rid = struct.unpack("<BBIBBI", resp_hdr)
                rbody = self._recv_exact(rlen) if rlen > 0 else b""
                if rid == req_id:
                    return rtype, err, rbody
        except Exception:
            self.close()
            raise

    def _recv_exact(self, n):
        buf = bytearray()
        while len(buf) < n:
            chunk = self.s.recv(n - len(buf))
            if not chunk:
                raise EOFError("Socket closed")
            buf.extend(chunk)
        return bytes(buf)

    def resume(self):
        rtype, err, body = self.send_cmd(0xAA)
        return rtype, err, body

    def _get_ram_bank(self):
        if self.ram_bank is not None:
            return self.ram_bank
        rtype, err, body = self.send_cmd(0x82)
        self.ram_bank = 1
        if err == 0 and len(body) >= 2:
            count = struct.unpack("<H", body[:2])[0]
            pos = 2
            for _ in range(count):
                esz = body[pos]
                bid = struct.unpack("<H", body[pos + 1 : pos + 3])[0]
                nlen = body[pos + 3]
                name = body[pos + 4 : pos + 4 + nlen].decode("ascii", errors="ignore")
                if name == "ram":
                    self.ram_bank = bid
                    break
                pos += 1 + esz
        return self.ram_bank

    def dump_ram(self):
        bank = self._get_ram_bank()
        cmd_body = struct.pack("<BHHBH", 0, 0x0000, 0xFFFF, 0, bank)
        rtype, err, body = self.send_cmd(0x01, cmd_body)
        if err != 0:
            self.resume()
            raise RuntimeError(f"Mem get failed with err {err}")
        data = body[2:]
        self.resume()
        return data

    def write_ram(self, addr, data):
        bank = self._get_ram_bank()
        end = addr + len(data) - 1
        cmd_body = struct.pack("<BHHBH", 0, addr, end, 0, bank) + bytes(data)
        rtype, err, body = self.send_cmd(0x02, cmd_body)
        self.resume()
        return err == 0

    def set_resource(self, name, val):
        nb = name.encode("ascii")
        if isinstance(val, int):
            body = struct.pack("<BB", 1, len(nb)) + nb + struct.pack("<B", 4) + struct.pack("<I", val)
        else:
            vb = str(val).encode("ascii")
            body = struct.pack("<BB", 0, len(nb)) + nb + struct.pack("<B", len(vb)) + vb
        rtype, err, rbody = self.send_cmd(0x52, body)
        self.resume()
        return err == 0


if __name__ == "__main__":
    import sys

    if len(sys.argv) < 2:
        print("Usage: python scripts/vice_mon.py dump <output.bin> | resource <name> <val>")
        sys.exit(1)
    mon = ViceMonitor()
    try:
        if sys.argv[1] == "dump":
            ram = mon.dump_ram()
            with open(sys.argv[2], "wb") as f:
                f.write(ram)
            print(f"Wrote {len(ram)} bytes to {sys.argv[2]}")
        elif sys.argv[1] == "resource":
            val = int(sys.argv[3]) if sys.argv[3].isdigit() else sys.argv[3]
            ok = mon.set_resource(sys.argv[2], val)
            print(f"set_resource({sys.argv[2]}, {val}) -> {ok}")
    finally:
        mon.close()
