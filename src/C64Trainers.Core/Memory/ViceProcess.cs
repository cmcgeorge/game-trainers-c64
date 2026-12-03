using System.Diagnostics;
using System.Runtime.InteropServices;

namespace C64Trainers.Core.Memory;

/// <summary>A running VICE C64 emulator, opened for reading and writing.</summary>
public sealed class ViceProcess : IHostMemory, IC64Memory, IDisposable
{
    /// <summary>Process names of VICE's C64 emulators. <c>x64sc</c> is the current one; <c>x64</c> is the older, faster core.</summary>
    public static readonly string[] ProcessNames = { "x64sc", "x64" };

    private readonly nint _handle;
    private ulong _ramBase;

    private ViceProcess(int id, string name, nint handle)
    {
        Id = id;
        Name = name;
        _handle = handle;
    }

    /// <summary>Windows process id.</summary>
    public int Id { get; }

    /// <summary>Process name without the extension.</summary>
    public string Name { get; }

    /// <summary>Host address of C64 address 0, once <see cref="Locate"/> has succeeded.</summary>
    public ulong RamBase => _ramBase;

    /// <summary>Opens every running VICE it can. <paramref name="denied"/> reports whether Windows refused access to one.</summary>
    public static List<ViceProcess> OpenAll(out bool denied)
    {
        denied = false;
        var result = new List<ViceProcess>();
        foreach (var name in ProcessNames)
        {
            foreach (var process in Process.GetProcessesByName(name))
            {
                using (process)
                {
                    const uint access = 0x0400 | 0x0010 | 0x0020 | 0x0008; // query, read, write, operation
                    nint handle = OpenProcess(access, false, process.Id);
                    if (handle == 0) { denied |= Marshal.GetLastWin32Error() == 5; continue; }
                    result.Add(new ViceProcess(process.Id, name, handle));
                }
            }
        }
        return result;
    }

    /// <summary>Finds the C64's RAM by looking for a game's signatures. False if the game is not loaded.</summary>
    public bool Locate(IReadOnlyList<MemorySignature> signatures, CancellationToken ct = default)
    {
        _ramBase = RamLocator.Find(this, signatures, ct) ?? 0;
        return _ramBase != 0;
    }

    /// <inheritdoc/>
    public bool TryRead(int address, Span<byte> buffer) =>
        _ramBase != 0 && address >= 0 && address + buffer.Length <= C64.RamSize &&
        Read(_ramBase + (ulong)address, buffer) == buffer.Length;

    /// <inheritdoc/>
    public unsafe bool TryWrite(int address, ReadOnlySpan<byte> data)
    {
        if (_ramBase == 0 || address < 0 || address + data.Length > C64.RamSize) return false;
        fixed (byte* p = data)
            return WriteProcessMemory(_handle, (nint)(_ramBase + (ulong)address), p, data.Length, out nint written) && written == data.Length;
    }

    /// <inheritdoc/>
    public unsafe int Read(ulong address, Span<byte> buffer)
    {
        fixed (byte* p = buffer)
        {
            // A region can shrink or vanish between being listed and being read; a short read is simply no data.
            return ReadProcessMemory(_handle, (nint)address, p, buffer.Length, out nint read) ? (int)read : 0;
        }
    }

    /// <inheritdoc/>
    public IEnumerable<HostRegion> WritableRegions()
    {
        const uint commit = 0x1000, guard = 0x100, writable = 0x04 | 0x08 | 0x40 | 0x80, image = 0x1000000;
        ulong address = 0;
        while (VirtualQueryEx(_handle, (nint)address, out var info, Marshal.SizeOf<MemoryInfo>()) != 0)
        {
            if (info.State == commit && (info.Protect & writable) != 0 && (info.Protect & guard) == 0)
                yield return new HostRegion(info.BaseAddress, info.RegionSize, info.Type == image);
            ulong next = info.BaseAddress + info.RegionSize;
            if (next <= address) yield break;
            address = next;
        }
    }

    /// <inheritdoc/>
    public void Dispose() => CloseHandle(_handle);

    /// <inheritdoc/>
    public override string ToString() => $"{Name}.exe (process {Id})";

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryInfo
    {
        public ulong BaseAddress;
        public ulong AllocationBase;
        public uint AllocationProtect;
        public uint PartitionId;
        public ulong RegionSize;
        public uint State;
        public uint Protect;
        public uint Type;
        public uint Padding;
    }

    [DllImport("kernel32", SetLastError = true)]
    private static extern nint OpenProcess(uint access, bool inherit, int id);

    [DllImport("kernel32", SetLastError = true)]
    private static extern bool CloseHandle(nint handle);

    [DllImport("kernel32", SetLastError = true)]
    private static extern unsafe bool ReadProcessMemory(nint process, nint address, byte* buffer, nint size, out nint read);

    [DllImport("kernel32", SetLastError = true)]
    private static extern unsafe bool WriteProcessMemory(nint process, nint address, byte* buffer, nint size, out nint written);

    [DllImport("kernel32", SetLastError = true)]
    private static extern nint VirtualQueryEx(nint process, nint address, out MemoryInfo info, nint size);
}
