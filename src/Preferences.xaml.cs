using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.Win32;

namespace Dyktuj;

internal partial class Preferences : Window
{
    bool listening;
    ModifierKeys mods;
    Key key;

    public Preferences(Settings s, Action<Settings,bool> apply)
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        SourceInitialized += (_,_) =>
        {
            int dark = 1;
            var h = new WindowInteropHelper(this).Handle;
            DwmSetWindowAttribute(h, 20, ref dark, 4);
            DwmSetWindowAttribute(h, 19, ref dark, 4);
        };
        GeneralTab.Checked += (_,_) => Switch(false);
        ModelTab.Checked += (_,_) => Switch(true);
        var devices = Recorder.Devices();
        if (!devices.Any(m => m.Id == s.Microphone)) devices.Add(new(s.Microphone, "Odłączony mikrofon"));
        Mic.ItemsSource = devices;
        Mic.SelectedItem = devices.First(d => d.Id == s.Microphone);
        key = s.Key; mods = s.Modifiers;
        Shortcut.Content = Settings.Shortcut(mods, key);
        Shortcut.Click += (_,_) => { Shortcut.Focus(); listening = true; Shortcut.Content = "Naciśnij skrót…"; };
        Shortcut.LostKeyboardFocus += (_,_) => EndShortcut();
        PreviewKeyDown += ReadKey;
        Sounds.IsChecked = s.Sounds; Paste.IsChecked = s.Paste; Keep.IsChecked = s.KeepAudio;
        Startup.IsChecked = Settings.Startup;
        SpeechLanguage.ItemsSource = new[] { "Polski", "Angielski" };
        SpeechLanguage.SelectedIndex = s.Language == "pl" ? 0 : 1;
        var times = new Dictionary<int,string> { [0]="Od razu", [15]="Po 15 sekundach", [30]="Po 30 sekundach",
            [60]="Po minucie", [180]="Po 3 minutach", [300]="Po 5 minutach", [600]="Po 10 minutach",
            [1800]="Po 30 minutach", [-1]="Przy zamknięciu" };
        times.TryAdd(s.GpuSeconds, $"Po {s.GpuSeconds} s");
        Retention.ItemsSource = times.Values;
        Retention.SelectedItem = times[s.GpuSeconds];
        var models = Settings.Models();
        if (s.Model.Length > 0 && !models.Any(m => m.Id == s.Model)) models.Add(new(s.Model, Settings.ModelName(s.Model)));
        Model.SelectionChanged += (_,_) =>
        {
            string path = (Model.SelectedItem as Choice)?.Id ?? "";
            ModelInfo.Text = !Settings.ValidModel(path) ? "Brak plików modelu. Wskaż lokalny folder CTranslate2." :
                path.Contains(@"\Buzz\Buzz\Cache\", StringComparison.OrdinalIgnoreCase) ? "Pamięć podręczna Buzza  ·  tylko odczyt" : path;
            ModelInfo.ToolTip = path;
        };
        foreach (var m in models) Model.Items.Add(m);
        Model.SelectedItem = models.FirstOrDefault(m => m.Id == s.Model) ?? models.FirstOrDefault();
        Browse.Click += (_,_) =>
        {
            var picker = new OpenFolderDialog { Title = "Wybierz folder z model.bin i tokenizer.json" };
            if (picker.ShowDialog(this) != true) return;
            if (!Settings.ValidModel(picker.FolderName))
            {
                Warning.Text = "Wymagany jest folder z model.bin, config.json i tokenizer.json.";
                return;
            }
            Warning.Text = "";
            var m = new Choice(picker.FolderName, Settings.ModelName(picker.FolderName));
            if (!Model.Items.Contains(m)) Model.Items.Add(m);
            Model.SelectedItem = m;
        };
        Prompt.TextChanged += (_,_) => UpdateCount();
        Prompt.Text = s.Prompt;
        UpdateCount();
        Cancel.Click += (_,_) => Close();
        Save.Click += (_,_) =>
        {
            if (Model.SelectedItem is not Choice selected || !Settings.ValidModel(selected.Id))
            {
                ModelTab.IsChecked = true;
                Warning.Text = "Wskaż dostępny model Faster Whisper.";
                return;
            }
            var next = s with
            {
                Key = key, Modifiers = mods, Microphone = ((Choice)Mic.SelectedItem).Id,
                Paste = Paste.IsChecked == true, Sounds = Sounds.IsChecked == true, KeepAudio = Keep.IsChecked == true,
                Prompt = Prompt.Text.Trim(), Language = SpeechLanguage.SelectedIndex == 1 ? "en" : "pl", Model = selected.Id,
                GpuSeconds = times.First(t => t.Value == (string)Retention.SelectedItem).Key
            };
            try { apply(next, Startup.IsChecked == true); Close(); }
            catch (Exception ex) { Warning.Text = ex.Message; }
        };
    }

    void UpdateCount()
    {
        Count.Text = $"{Prompt.Text.Length} / 650";
        Hint.Visibility = Prompt.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    void Switch(bool speech)
    {
        General.Visibility = speech ? Visibility.Collapsed : Visibility.Visible;
        Transcription.Visibility = speech ? Visibility.Visible : Visibility.Collapsed;
        Warning.Text = ""; Scroller.ScrollToHome();
    }

    void EndShortcut()
    {
        listening = false;
        Shortcut.Content = Settings.Shortcut(mods, key);
    }

    void ReadKey(object sender, KeyEventArgs e)
    {
        if (!listening) return;
        e.Handled = true;
        var k = e.Key == Key.System ? e.SystemKey : e.Key;
        if (k == Key.Escape) { EndShortcut(); return; }
        if (k is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin) return;
        if (k == Key.None || k == Key.Return || (Keyboard.Modifiers == ModifierKeys.None && k is not (>= Key.F1 and <= Key.F24)))
        { Warning.Text = "Użyj klawisza z Ctrl, Alt, Shift, Win lub wybierz F1–F24."; return; }
        mods = Keyboard.Modifiers; key = k;
        Warning.Text = "";
        EndShortcut();
    }

    [DllImport("dwmapi")] static extern int DwmSetWindowAttribute(nint h, int attr, ref int value, int size);
}