using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;

namespace Dyktuj;

internal sealed class Engine : IDisposable
{
    Process? worker;
    SafeFileHandle? job;
    readonly DispatcherTimer timer = new();

    public Engine() => timer.Tick += (_, _) => Release();

    public async Task<string> Run(Settings s, string wav)
    {
        timer.Stop();
        if (!Settings.ValidModel(s.Model))
            throw new InvalidDataException("Wybierz w ustawieniach lokalny model Faster Whisper (CTranslate2).");
        if (worker == null || worker.HasExited)
        {
            Release();
            Start();
        }
        var process = worker!;
        string request = JsonSerializer.Serialize(new { model = s.Model, wav, language = s.Language, prompt = s.Prompt });
        await process.StandardInput.WriteLineAsync(request);
        string? response = await process.StandardOutput.ReadLineAsync();
        if (worker != process) throw new OperationCanceledException();
        if (response == null)
            throw new InvalidOperationException("Silnik zakończył pracę. Sprawdź biblioteki CUDA i wolną pamięć GPU.");
        using var doc = JsonDocument.Parse(response);
        var root = doc.RootElement;
        if (root.TryGetProperty("error", out var error)) throw new InvalidOperationException(error.GetString());
        string text = root.GetProperty("text").GetString() ?? "";
        if (s.GpuSeconds == 0) Release();
        else if (s.GpuSeconds > 0) { timer.Interval = TimeSpan.FromSeconds(s.GpuSeconds); timer.Start(); }
        return text;
    }

    void Start()
    {
        var dir = AppContext.BaseDirectory;
        string python = Path.GetFullPath(Path.Combine(dir, @"..\runtime\python.exe"));
        if (!File.Exists(python)) throw new FileNotFoundException("Brak środowiska Dyktuj. Uruchom Install.ps1.");
        var utf8 = new UTF8Encoding(false);
        var start = new ProcessStartInfo(python)
        {
            WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = utf8, StandardOutputEncoding = utf8
        };
        foreach (var arg in new[] { "-B", "-u", "-X", "utf8", Path.Combine(dir, "worker.py") }) start.ArgumentList.Add(arg);
        // KILL_ON_JOB_CLOSE działa również po awarii lub wymuszonym zamknięciu interfejsu.
        job = CreateJobObject(0, null);
        var limits = new Limits { Flags = 0x2000 };
        if (job.IsInvalid || !SetInformationJobObject(job, 9, ref limits, (uint)Marshal.SizeOf<Limits>()))
            throw new Win32Exception();
        worker = Process.Start(start) ?? throw new InvalidOperationException("Nie można uruchomić silnika.");
        if (!AssignProcessToJobObject(job, worker.Handle))
        {
            var ex = new Win32Exception();
            if (!worker.HasExited) worker.Kill();
            throw ex;
        }
        worker.BeginErrorReadLine();
    }

    public void Release()
    {
        timer.Stop();
        var p = worker;
        worker = null;
        job?.Dispose();
        job = null;
        if (p == null) return;
        try
        {
            if (!p.WaitForExit(1500)) { p.Kill(); p.WaitForExit(1500); }
        }
        catch (InvalidOperationException) { }
        finally { p.Dispose(); }
    }

    public void Dispose() => Release();

    // JOBOBJECT_EXTENDED_LIMIT_INFORMATION dla Windows x64.
    [StructLayout(LayoutKind.Explicit, Size = 144)]
    struct Limits { [FieldOffset(16)] internal uint Flags; }
    [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern SafeFileHandle CreateJobObject(nint attributes, string? name);
    [DllImport("kernel32", SetLastError = true)]
    static extern bool SetInformationJobObject(SafeFileHandle h, int kind, ref Limits info, uint size);
    [DllImport("kernel32", SetLastError = true)]
    static extern bool AssignProcessToJobObject(SafeFileHandle job, nint process);
}