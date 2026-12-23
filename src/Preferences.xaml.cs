using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.Win32;

namespace Dyktuj;

internal partial class Preferences : Window
{
    readonly int[] durations;
    Strings Labels => (Strings)DataContext;
    bool listening;
    ModifierKeys mods;
    Key key;

    public Preferences(Settings s, Action<Settings,bool> apply, bool setup = false)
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
        GeneralTab.Checked += (_,_) => Switch(General);
        ModelTab.Checked += (_,_) => Switch(Transcription);
        DownloadsTab.Checked += (_,_) => Switch(Downloads);
        Catalog.SelectionChanged += (_,_) => UpdateAction();
        Closing += (_,e) =>
        {
            if (download == null) return;
            e.Cancel = true;
            closeAfterCancel = true;
            download.Cancel();
        };
        key = s.Key; mods = s.Modifiers;
        durations = new[] { 0, 15, 30, 60, 180, 300, 600, 1800, -1 }.Union(new[] { s.GpuSeconds }).ToArray();
        UiLanguage.ItemsSource = new[] { "Polski", "English" };
        UiLanguage.SelectedIndex = s.UiLanguage == "en" ? 1 : 0;
        UpdateLanguage(s.Microphone, s.Language == "en" ? 1 : 0, Array.IndexOf(durations, s.GpuSeconds));
        UiLanguage.SelectionChanged += (_,_) =>
            UpdateLanguage(((Choice)Mic.SelectedItem).Id, SpeechLanguage.SelectedIndex, Retention.SelectedIndex);
        Shortcut.Click += (_,_) => { Shortcut.Focus(); listening = true; Shortcut.Content = Labels.PressShortcut; };
        Shortcut.LostKeyboardFocus += (_,_) => EndShortcut();
        PreviewKeyDown += ReadKey;
        Sounds.IsChecked = s.Sounds; Paste.IsChecked = s.Paste; Keep.IsChecked = s.KeepAudio;
        Startup.IsChecked = Settings.Startup;
        var models = Settings.Models();
        if (s.Model.Length > 0 && !models.Any(m => m.Id == s.Model)) models.Add(new(s.Model, Settings.ModelName(s.Model)));
        Model.SelectionChanged += (_,_) => UpdateModelInfo();
        foreach (var m in models) Model.Items.Add(m);
        Model.SelectedItem = models.FirstOrDefault(m => m.Id == s.Model) ?? models.FirstOrDefault();
        Browse.Click += (_,_) =>
        {
            var picker = new OpenFolderDialog { Title = Labels.FolderTitle };
            if (picker.ShowDialog(this) != true) return;
            if (!Settings.ValidModel(picker.FolderName))
            {
                Warning.Text = Labels.InvalidFolder;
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
        Cancel.Click += (_,_) =>
        {
            if (download != null) download.Cancel();
            else Close();
        };
        Save.Click += async (_,_) =>
        {
            if (DownloadsTab.IsChecked == true && !await SelectModel()) return;
            var model = (Model.SelectedItem as Choice)?.Id ?? s.Model;
            if (!Settings.ValidModel(model) && Settings.ValidModel(s.Model))
            {
                ModelTab.IsChecked = true;
                Warning.Text = Labels.ModelRequired;
                return;
            }
            var next = s with
            {
                Key = key, Modifiers = mods, Microphone = ((Choice)Mic.SelectedItem).Id,
                Paste = Paste.IsChecked == true, Sounds = Sounds.IsChecked == true, KeepAudio = Keep.IsChecked == true,
                UiLanguage = UiLanguage.SelectedIndex == 1 ? "en" : "pl",
                Prompt = Prompt.Text.Trim(), Language = SpeechLanguage.SelectedIndex == 1 ? "en" : "pl", Model = model,
                GpuSeconds = durations[Retention.SelectedIndex]
            };
            try { apply(next, Startup.IsChecked == true); Close(); }
            catch (Exception ex) { Warning.Text = ex.Message; }
        };
        if (setup) DownloadsTab.IsChecked = true;
    }

    void UpdateLanguage(string microphone, int speechIndex, int retentionIndex)
    {
        DataContext = Strings.For(UiLanguage.SelectedIndex == 1 ? "en" : "pl");
        var devices = Recorder.Devices(Labels);
        if (!devices.Any(m => m.Id == microphone)) devices.Add(new(microphone, Labels.MissingMic));
        Mic.ItemsSource = devices;
        Mic.SelectedItem = devices.First(d => d.Id == microphone);
        SpeechLanguage.ItemsSource = new[] { Labels.Polish, Labels.English };
        SpeechLanguage.SelectedIndex = speechIndex;
        Retention.ItemsSource = durations.Select(Labels.ReleaseAfter).ToArray();
        Retention.SelectedIndex = retentionIndex;
        EndShortcut();
        UpdateModelInfo();
        if (detected) ShowCatalog();
        UpdateAction();
        Warning.Text = "";
    }

    void UpdateModelInfo()
    {
        string path = (Model.SelectedItem as Choice)?.Id ?? "";
        ModelInfo.Text = !Settings.ValidModel(path) ? Labels.ModelMissing :
            Settings.InBuzz(path) ? Labels.BuzzCache : path;
        ModelInfo.ToolTip = path;
    }

    void UpdateCount()
    {
        Count.Text = $"{Prompt.Text.Length} / 650";
        Hint.Visibility = Prompt.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    void Switch(FrameworkElement tab)
    {
        foreach (var panel in new[] { General, Transcription, Downloads })
            panel.Visibility = panel == tab ? Visibility.Visible : Visibility.Collapsed;
        Warning.Text = ""; Scroller.ScrollToHome();
        if (tab == Downloads) CheckGpu();
        UpdateAction();
    }

    void EndShortcut()
    {
        listening = false;
        Shortcut.Content = Labels.Shortcut(mods, key);
    }

    void ReadKey(object sender, KeyEventArgs e)
    {
        if (!listening) return;
        e.Handled = true;
        var k = e.Key == Key.System ? e.SystemKey : e.Key;
        if (k == Key.Escape) { EndShortcut(); return; }
        if (k is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin) return;
        if (k == Key.None || k == Key.Return || (Keyboard.Modifiers == ModifierKeys.None && k is not (>= Key.F1 and <= Key.F24)))
        { Warning.Text = Labels.InvalidShortcut; return; }
        mods = Keyboard.Modifiers; key = k;
        Warning.Text = "";
        EndShortcut();
    }

    [DllImport("dwmapi")] static extern int DwmSetWindowAttribute(nint h, int attr, ref int value, int size);
}
