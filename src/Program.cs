using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace Dyktuj;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        using var signal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Dyktuj.ShowSettings", out bool first);
        if (!first) { signal.Set(); return; }
        using var running = new Mutex(false, @"Local\Dyktuj.Running");
        System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        using var tray = new Tray();
        var wait = ThreadPool.RegisterWaitForSingleObject(signal, (_, _) =>
            app.Dispatcher.BeginInvoke(tray.ShowSettings), null, Timeout.Infinite, false);
        app.SessionEnding += (_,_) => tray.Dispose();
        try
        {
            if (tray.NeedsModelSetup || args.Contains("--settings")) app.Dispatcher.BeginInvoke(tray.ShowSettings);
            app.Run();
        }
        finally { wait.Unregister(null); }
    }
}

internal sealed class Tray : IDisposable
{
    readonly Forms.NotifyIcon icon = new();
    readonly Forms.ContextMenuStrip menu = new() { Renderer = new Appearance.DarkMenu(), ShowImageMargin = false, ShowCheckMargin = true };
    readonly System.Drawing.Icon[] icons = Enum.GetValues<Mode>().Select(Appearance.IconFor).ToArray();
    readonly Hotkey hotkey;
    readonly Engine engine = new();
    readonly Dispatcher ui = Dispatcher.CurrentDispatcher;
    readonly Forms.ToolStripMenuItem toggle, cancel, copy, pause, prefs, startup, errorItem;
    Settings settings;
    Strings Labels => settings.Text;
    Mode mode;
    string last = "", error = "";
    string? wav;
    Recorder? recorder;
    Overlay? panel;
    Preferences? dialog;
    PasteTarget? target;
    int generation;
    bool closed;

    internal bool NeedsModelSetup => !Settings.Configured || !Settings.ValidModel(settings.Model);

    public Tray()
    {
        settings = Settings.Load(out var warning);
        hotkey = new Hotkey(Toggle);
        hotkey.CloseRequested += () => ui.BeginInvoke(Exit);
        Forms.ToolStripMenuItem Add(Func<string> label, Action click)
        {
            var item = new Forms.ToolStripMenuItem(label()) { Padding = new Forms.Padding(3,6,14,6) };
            menu.Opening += (_, _) => item.Text = label();
            item.Click += (_,_) => click();
            menu.Items.Add(item);
            return item;
        }
        toggle = Add(() => mode == Mode.Recording ? Labels.StopRecording : Labels.StartRecording, Toggle);
        cancel = Add(() => mode == Mode.Working ? Labels.CancelTranscription : Labels.CancelRecording, Cancel);
        copy = Add(() => Labels.CopyLast, CopyLast);
        menu.Items.Add(new Forms.ToolStripSeparator());
        pause = Add(() => mode == Mode.Paused ? Labels.Resume : Labels.Pause, Pause);
        prefs = Add(() => Labels.Settings, ShowSettings);
        startup = Add(() => Labels.Startup, () =>
        {
            try { Settings.Startup = !Settings.Startup; }
            catch (Exception ex) { Notify(ex.Message, true); }
        });
        errorItem = Add(() => Labels.ErrorDetails, () => MessageBox.Show(error, "Dyktuj", MessageBoxButton.OK, MessageBoxImage.Warning));
        menu.Items.Add(new Forms.ToolStripSeparator());
        Add(() => Labels.Exit, Exit);
        menu.Opening += (_, _) =>
        {
            bool busy = mode is Mode.Recording or Mode.Working;
            toggle.ShortcutKeyDisplayString = Labels.Shortcut(settings.Modifiers, settings.Key);
            toggle.Enabled = mode is not (Mode.Paused or Mode.Working) && dialog == null;
            cancel.Enabled = busy;
            copy.Enabled = last.Length > 0 && !busy;
            prefs.Enabled = !busy;
            pause.Enabled = !busy && dialog == null;
            startup.Checked = Settings.Startup;
            startup.Enabled = dialog == null;
            errorItem.Visible = mode == Mode.Error;
        };
        icon.ContextMenuStrip = menu;
        icon.MouseDoubleClick += (_,e) => { if (e.Button == Forms.MouseButtons.Left) ShowSettings(); };
        Set(Mode.Ready);
        icon.Visible = true;
        try
        {
            hotkey.Register(settings);
            if (!Settings.ValidModel(settings.Model)) { error = Labels.ChooseModel; Set(Mode.Error); }
            if (warning != null) Notify(warning, true);
        }
        catch (Exception ex) { Fail(ex.Message); }
    }

    void Exit()
    {
        Dispose();
        Application.Current.Shutdown();
    }

    void Set(Mode next)
    {
        mode = next;
        icon.Icon = icons[(int)mode];
        string label = mode switch
        {
            Mode.Recording => Labels.Recording, Mode.Working => Labels.Transcription, Mode.Paused => Labels.Paused,
            Mode.Error => Labels.TrayError, _ => Labels.Ready
        };
        icon.Text = $"Dyktuj · {label}\n{Labels.Shortcut(settings.Modifiers, settings.Key)}";
    }

    void Notify(string message, bool problem = false)
    {
        if (!closed) icon.ShowBalloonTip(3500, "Dyktuj", message.Length > 235 ? message[..232]+"…" : message,
            problem ? Forms.ToolTipIcon.Warning : Forms.ToolTipIcon.Info);
    }

    void Fail(string message)
    {
        error = message;
        Set(Mode.Error);
        Notify(message, true);
    }

    void Pause()
    {
        if (mode == Mode.Paused)
        {
            try { hotkey.Register(settings); Set(Mode.Ready); }
            catch (Exception ex) { Fail(ex.Message); }
        }
        else { hotkey.Clear(); engine.Release(); Set(Mode.Paused); }
    }

    public void ShowSettings()
    {
        if (closed || mode is Mode.Recording or Mode.Working) return;
        if (dialog != null) { dialog.WindowState = WindowState.Normal; dialog.Activate(); return; }
        dialog = new Preferences(settings, Apply, NeedsModelSetup);
        dialog.Closed += (_, _) => dialog = null;
        dialog.Show();
        dialog.Activate();
    }

    void Apply(Settings next, bool startupEnabled)
    {
        bool change = mode != Mode.Paused && (!hotkey.Registered || settings.Modifiers != next.Modifiers || settings.Key != next.Key);
        bool original = Settings.Startup;
        if (change) hotkey.Register(next);
        try
        {
            if (original != startupEnabled) Settings.Startup = startupEnabled;
            next.Save();
        }
        catch
        {
            if (change) hotkey.Register(settings);
            if (original != startupEnabled) Settings.Startup = original;
            throw;
        }
        if (settings.Model != next.Model || settings.GpuSeconds != next.GpuSeconds) engine.Release();
        settings = next;
        if (mode != Mode.Paused && !Settings.ValidModel(settings.Model)) Fail(Labels.ChooseModel);
        else Set(mode == Mode.Paused ? mode : Mode.Ready);
    }

    void Toggle()
    {
        if (closed || dialog != null || mode == Mode.Paused || mode == Mode.Working) return;
        if (mode == Mode.Recording)
        {
            try
            {
                target = settings.Paste ? new PasteTarget() : null;
                Set(Mode.Working);
                panel?.Transcribing(Labels.Transcribing);
                recorder!.Stop();
            }
            catch (Exception ex) { Cancel(); Fail(ex.Message); }
            return;
        }
        panel?.Close();
        if (!Settings.ValidModel(settings.Model)) { ShowSettings(); return; }
        try
        {
            var dir = Path.Combine(Settings.Home, settings.KeepAudio ? "Nagrania" : "Temp");
            Directory.CreateDirectory(dir);
            wav = Path.Combine(dir, $"Dyktuj-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.wav");
            var rec = recorder = new Recorder();
            rec.Finished += ex => ui.BeginInvoke(() => Stopped(rec, ex));
            rec.Start(settings, wav);
            Set(Mode.Recording);
            panel = new Overlay(rec);
            panel.Closed += (sender, _) => { if (panel == sender) panel = null; };
            panel.Show();
            if (settings.Sounds) SystemSounds.Asterisk.Play();
        }
        catch (Exception ex)
        {
            Cancel();
            Fail(Labels.StartFailed + "\n" + ex.Message);
        }
    }

    void CloseRecorder()
    {
        var rec = recorder; recorder = null;
        rec?.Dispose();
    }

    async void Stopped(Recorder rec, Exception? ex)
    {
        if (closed || rec != recorder) return;
        int ticket = ++generation;
        try
        {
            CloseRecorder();
            if (settings.Sounds) SystemSounds.Beep.Play();
            if (ex != null) throw ex;
            if (mode != Mode.Working) throw new IOException(Labels.RecordingInterrupted);
            if (new FileInfo(wav!).Length < 1000)
            {
                FinishAudio(false);
                panel?.Finish(Labels.TooShort, Labels.Unchanged, warning: true);
                Set(Mode.Ready);
                return;
            }
            string text = await engine.Run(settings, wav!);
            if (ticket != generation || closed) return;
            FinishAudio(false);
            if (text.Length != 0)
            {
                last = text;
                uint version = await LocalClipboard.Copy(hotkey.Handle, text, Labels, () => ticket == generation && !closed);
                await Dispatcher.Yield(DispatcherPriority.Background);
                if (ticket != generation || closed) return;
                if (version != 0 && LocalClipboard.Version() != version)
                    panel?.Finish(Labels.ClipboardChanged, Labels.CopyAgain, warning: true);
                else
                {
                    bool manual = target != null && !target.TryPaste(version);
                    panel?.Finish(manual ? Labels.PasteManually : Labels.Done, Labels.Copied);
                }
            }
            else panel?.Finish(Labels.NoSpeech, Labels.Unchanged, warning: true);
            Set(Mode.Ready);
        }
        catch (Exception failure)
        {
            if (ticket != generation || closed) return;
            engine.Release();
            panel?.Finish(Labels.Failed, Labels.SeeMenu, warning: true);
            string details = failure.Message;
            if (wav != null && File.Exists(wav)) details = $"{Labels.SavedRecording}\n{details}\n\n{wav}";
            wav = null;
            Fail(details);
        }
        finally
        {
            if (ticket == generation) { target?.Dispose(); target = null; }
        }
    }

    async void CopyLast()
    {
        if (last.Length == 0) return;
        try { await LocalClipboard.Copy(hotkey.Handle, last, Labels, () => !closed); }
        catch (Exception ex) { Notify(ex.Message, true); }
    }

    void FinishAudio(bool cancelled)
    {
        if (wav != null && (cancelled || !settings.KeepAudio))
        {
            try { File.Delete(wav); }
            catch (Exception ex) { Notify($"{Labels.DeleteFailed}: {ex.Message}", true); }
        }
        wav = null;
    }

    void Cancel()
    {
        ++generation;
        panel?.Close();
        target?.Dispose(); target = null;
        try { CloseRecorder(); }
        catch (Exception ex) { Notify(ex.Message, true); }
        engine.Release();
        FinishAudio(true);
        if (!closed) Set(Mode.Ready);
    }

    public void Dispose()
    {
        if (closed) return;
        closed = true;
        hotkey.Dispose();
        Cancel();
        dialog?.Close();
        icon.Visible = false;
        icon.Dispose(); menu.Dispose();
        foreach (var ico in icons) ico.Dispose();
    }
}
