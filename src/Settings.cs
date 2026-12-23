using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Win32;

namespace Dyktuj;

internal sealed record Settings
{
    internal static readonly string Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Dyktuj");
    static readonly string FileName = Path.Combine(Home, "ustawienia.json");
    internal static bool Configured => File.Exists(FileName);
    public string Microphone { get; init; } = "";
    public string Model { get; init; } = "";
    public string UiLanguage { get; init; } = "en";
    internal Strings Text => Strings.For(UiLanguage);
    public string Language { get; init; } = "en";
    public string Prompt { get; init; } = "";
    public bool Paste { get; init; } = true;
    public bool Sounds { get; init; }
    public bool KeepAudio { get; init; }
    public int GpuSeconds { get; init; } = 60;
    public ModifierKeys Modifiers { get; init; } = ModifierKeys.Control | ModifierKeys.Alt;
    public Key Key { get; init; } = Key.Space;

    internal static Settings Load(out string? error)
    {
        error = null;
        if (File.Exists(FileName))
        {
            try
            {
                var s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FileName));
                if (s != null && s.Language is "pl" or "en" && s.Prompt != null && s.Microphone != null &&
                    s.Model != null && s.GpuSeconds is >= -1 and <= 86400 && s.Key != Key.None && Enum.IsDefined(s.Key) &&
                    (s.Modifiers != ModifierKeys.None || s.Key is >= Key.F1 and <= Key.F24))
                    return s.UiLanguage is "pl" or "en" ? s : s with { UiLanguage = "en" };
                throw new InvalidDataException();
            }
            catch { error = Strings.For("en").SettingsFailed; }
        }
        var mic = Recorder.Devices(Strings.For("en")).FirstOrDefault(d => d.Label.Contains("C922", StringComparison.OrdinalIgnoreCase));
        return new Settings { Microphone = mic?.Id ?? "", Model = Models().FirstOrDefault()?.Id ?? "" };
    }

    internal void Save()
    {
        Directory.CreateDirectory(Home);
        File.WriteAllText(FileName + ".tmp", JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(FileName + ".tmp", FileName, true);
    }

    internal static bool ValidModel(string dir) =>
        Path.IsPathFullyQualified(dir) && !dir.StartsWith(@"\\") &&
        new[] { "config.json", "model.bin", "tokenizer.json" }.All(n => Nonempty(Path.Combine(dir, n)));

    static bool Nonempty(string file)
    {
        try
        {
            // Hugging Face snapshots can be zero-length symbolic links to the actual files.
            if (!File.Exists(file)) return false;
            using var handle = File.OpenHandle(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return RandomAccess.GetLength(handle) > 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    internal static bool InBuzz(string path) => path.Contains(@"\Buzz\Buzz\Cache\", StringComparison.OrdinalIgnoreCase);

    internal static string ModelName(string dir)
    {
        string? group = Directory.GetParent(dir)?.Parent?.Name;
        var name = group?.StartsWith("models--") == true ? group.Split("--").Last() : Path.GetFileName(dir);
        return ModelSpec.All.FirstOrDefault(m => name.Equals(m.DirectoryName, StringComparison.OrdinalIgnoreCase))?.Name ?? name;
    }

    internal static List<Choice> Models()
    {
        var list = new List<Choice>();
        foreach (var root in new[] {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Buzz\Buzz\Cache\models"),
            Path.Combine(Home, "Modele") })
        {
            if (!Directory.Exists(root)) continue;
            try
            {
                foreach (string dir in Directory.EnumerateDirectories(root))
                {
                    if (ValidModel(dir)) list.Add(new(dir, ModelName(dir)));
                    string snaps = Path.Combine(dir, "snapshots");
                    if (!Directory.Exists(snaps)) continue;
                    foreach (string sub in Directory.EnumerateDirectories(snaps).OrderByDescending(Directory.GetLastWriteTimeUtc))
                        if (ValidModel(sub)) list.Add(new(sub, ModelName(sub)));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        return list.OrderByDescending(c => c.Label == "Large-v3-turbo").ToList();
    }

    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static string Command => $"\"{Environment.ProcessPath}\"";
    internal static bool Startup
    {
        get => string.Equals(Registry.GetValue(@"HKEY_CURRENT_USER\" + RunKey, "Dyktuj", null) as string, Command, StringComparison.OrdinalIgnoreCase);
        set
        {
            using var k = Registry.CurrentUser.CreateSubKey(RunKey);
            if (value) k.SetValue("Dyktuj", Command);
            else if (Startup) k.DeleteValue("Dyktuj", false);
        }
    }
}

internal sealed record Choice(string Id, string Label)
{
    public override string ToString() => Label;
}
