using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace Dyktuj;

internal sealed class Recorder : IDisposable
{
    MMDevice? device;
    WasapiCapture? input;
    WaveFileWriter? writer;
    volatile float level;
    public float Level => level;
    public event Action<Exception?>? Finished;

    internal static List<Choice> Devices(Strings text)
    {
        var list = new List<Choice> { new("", text.DefaultMic) };
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            foreach (var dev in enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
                using (dev) list.Add(new(dev.ID, dev.FriendlyName));
        }
        catch (COMException) { }
        return list;
    }

    public void Start(Settings settings, string path)
    {
        using var e = new MMDeviceEnumerator();
        var id = settings.Microphone;
        device = id == "" ? e.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia) : e.GetDevice(id);
        if (device.State != DeviceState.Active) throw new InvalidOperationException(settings.Text.MicDisconnected);
        // Windows wykonuje konwersję formatu w trybie współdzielonym.
        input = new WasapiCapture(device, true, 80) { WaveFormat = new WaveFormat(16000, 16, 1) };
        writer = new WaveFileWriter(path, input.WaveFormat);
        input.DataAvailable += Write;
        input.RecordingStopped += (_, ev) => Finished?.Invoke(ev.Exception);
        input.StartRecording();
    }

    void Write(object? sender, WaveInEventArgs e)
    {
        if (e.BytesRecorded == 0) return;
        writer!.Write(e.Buffer, 0, e.BytesRecorded);
        int peak = 0;
        foreach (short sample in MemoryMarshal.Cast<byte, short>(e.Buffer.AsSpan(0, e.BytesRecorded)))
            peak = Math.Max(peak, Math.Abs((int)sample));
        level = Math.Max(level * 0.63f, MathF.Sqrt(peak / 32768f));
    }

    public void Stop() => input?.StopRecording();

    public void Dispose()
    {
        Finished = null;
        try { input?.Dispose(); }
        finally
        {
            device?.Dispose();
            writer?.Dispose();
            writer = null;
            input = null;
            device = null;
        }
    }
}
