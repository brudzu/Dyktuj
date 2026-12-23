// Runs in the Windows .NET Framework, before downloading the app's .NET Desktop runtime.
// No network, WMI, device identifiers, or external tools. Match CUDA device 0 used by worker.py.
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

internal static class Probe
{
    const string Cuda = "nvcuda.dll";
    [DllImport(Cuda)] static extern int cuInit(uint flags);
    [DllImport(Cuda)] static extern int cuDriverGetVersion(out int version);
    [DllImport(Cuda)] static extern int cuDeviceGet(out int device, int ordinal);
    [DllImport(Cuda, CharSet = CharSet.Ansi, ExactSpelling = true)]
    static extern int cuDeviceGetName(StringBuilder name, int length, int device);
    [DllImport(Cuda)] static extern int cuDeviceTotalMem_v2(out UIntPtr bytes, int device);
    [DllImport(Cuda)] static extern int cuDeviceComputeCapability(out int major, out int minor, int device);

    static bool HasDesktop(string root)
    {
        var framework = Path.Combine(root, "shared", "Microsoft.WindowsDesktop.App");
        if (!Directory.Exists(framework) || !File.Exists(Path.Combine(root, "dotnet.exe"))) return false;
        var host = Path.Combine(root, "host", "fxr");
        if (!Directory.Exists(host) || !Array.Exists(Directory.GetDirectories(host), dir => {
            Version fx;
            return Version.TryParse(Path.GetFileName(dir), out fx) && fx.Major >= 10 &&
                File.Exists(Path.Combine(dir, "hostfxr.dll"));
        })) return false;
        foreach (var path in Directory.GetDirectories(framework, "10.0.*"))
        {
            Version version;
            var name = Path.GetFileName(path);
            if (Version.TryParse(name, out version) && version >= new Version(10, 0, 15) &&
                File.Exists(Path.Combine(path, "PresentationFramework.dll")) &&
                File.Exists(Path.Combine(path, "System.Windows.Forms.dll")) &&
                File.Exists(Path.Combine(root, "shared", "Microsoft.NETCore.App", name, "coreclr.dll"))) return true;
        }
        return false;
    }

    static int Main(string[] args)
    {
        if (args.Length != 1) return 1;
        try
        {
            int driver, dev, major, minor;
            UIntPtr memory;
            var gpu = new StringBuilder(256);
            if (cuInit(0) != 0 || cuDeviceGet(out dev, 0) != 0 ||
                cuDriverGetVersion(out driver) != 0 || cuDeviceGetName(gpu, gpu.Capacity, dev) != 0 ||
                cuDeviceTotalMem_v2(out memory, dev) != 0 ||
                cuDeviceComputeCapability(out major, out minor, dev) != 0) return 2;

            string root = Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\dotnet\Setup\InstalledVersions\x64",
                "InstallLocation", null) as string;
            if (String.IsNullOrEmpty(root))
                root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet");

            using (var file = new StreamWriter(args[0], false, Encoding.ASCII))
            {
                file.WriteLine("[system]");
                file.WriteLine("GPU=" + gpu.ToString().Replace('\r', ' ').Replace('\n', ' '));
                file.WriteLine("VRAM=" + (memory.ToUInt64() >> 20));
                file.WriteLine("Desktop=" + (HasDesktop(root) ? "1" : "0"));
            }
            if (driver < 12000) return 3;
            if (major < 7 || memory.ToUInt64() < 967000000UL) return 4;
            return 0;
        }
        catch (DllNotFoundException) { return 2; }
        catch (EntryPointNotFoundException) { return 3; }
        catch (Exception) { return 1; }
    }
}
