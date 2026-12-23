using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Dyktuj;

internal partial class Preferences
{
    sealed record Row(ModelSpec Spec, Choice? Local, string Badge, string Note, string Source)
    {
        public string Size => ModelSpec.Size(Spec.Bytes);
        public override string ToString() => $"{Spec.Name} {Size} {Badge} {Source}";
    }

    CudaGpu? gpu;
    bool checking, detected, closeAfterCancel;
    CancellationTokenSource? download;

    async void CheckGpu()
    {
        if (checking) return;
        if (!detected)
        {
            checking = true;
            GpuName.Text = Labels.Detecting;
            gpu = await Task.Run(CudaGpu.Detect);
            checking = false;
            detected = true;
        }
        ShowCatalog();
    }

    void ShowCatalog()
    {
        var recommended = gpu?.Recommendation;
        GpuName.Text = gpu == null ? Labels.NoGpu : $"{gpu.Name}  ·  {gpu.GiB:0.0} GiB VRAM";
        GpuAdvice.Text = recommended == null ? Labels.Unsupported : Labels.Suggestion(recommended.Name);
        var selected = (Catalog.SelectedItem as Row)?.Spec;
        var local = Model.Items.Cast<Choice>().Where(c => Settings.ValidModel(c.Id))
            .OrderByDescending(c => c == Model.SelectedItem as Choice).ThenBy(c => Settings.InBuzz(c.Id)).ToList();
        var rows = ModelSpec.All.Select(spec =>
        {
            var match = local.FirstOrDefault(c => c.Label.Equals(spec.Name, StringComparison.OrdinalIgnoreCase));
            return new Row(spec, match, spec == recommended ? Labels.Recommended : "", Labels.ModelDescription(spec),
                match == null ? "" : Settings.InBuzz(match.Id) ? Labels.FromBuzz : Labels.Available);
        }).ToArray();
        Catalog.ItemsSource = rows;
        Catalog.SelectedItem = rows.FirstOrDefault(r => r.Spec == (selected ?? recommended));
        UpdateAction();
    }

    void UpdateAction()
    {
        if (download != null) return;
        Warning.Text = "";
        bool models = DownloadsTab.IsChecked == true;
        var row = Catalog.SelectedItem as Row;
        Save.IsEnabled = !models || row != null && gpu?.Recommendation != null;
        Save.Content = !models ? Labels.Save : row?.Local == null ? Labels.DownloadSave : Labels.UseModel;
        DownloadNote.Text = row?.Local == null ? Labels.DownloadHint : Labels.UseHint;
        DownloadNote.ToolTip = row?.Local?.Id;
    }

    async Task<bool> SelectModel()
    {
        if (Catalog.SelectedItem is not Row row || download != null) return false;
        if (row.Local != null && Settings.ValidModel(row.Local.Id))
        {
            Model.SelectedItem = row.Local;
            return true;
        }
        if (row.Local != null)
        {
            ShowCatalog();
            Warning.Text = Labels.ModelMissing;
            return false;
        }

        using var cts = new CancellationTokenSource();
        download = cts;
        Tabs.IsEnabled = Save.IsEnabled = Catalog.IsEnabled = false;
        Cancel.Content = Labels.StopDownload;
        Warning.Text = "";
        Footer.Text = "";
        DownloadProgress.Maximum = row.Spec.Bytes;
        DownloadProgress.Value = 0;
        DownloadProgress.Visibility = Visibility.Visible;
        Scroller.ScrollToEnd();
        void Report(long bytes)
        {
            if (download != cts) return;
            DownloadProgress.Value = bytes;
            DownloadNote.Text = $"{row.Spec.Name}   ·   {100 * bytes / row.Spec.Bytes}%   ·   {ModelSpec.Size(bytes)} / {row.Size}";
        }
        Report(0);
        string error = "";
        try
        {
            var folder = await ModelDownload.Install(row.Spec, Settings.Home, Labels, new Progress<long>(Report), cts.Token);
            var choice = new Choice(folder, row.Spec.Name);
            if (!Model.Items.Contains(choice)) Model.Items.Add(choice);
            Model.SelectedItem = choice;
            ShowCatalog();
            return !cts.IsCancellationRequested;
        }
        catch (OperationCanceledException) { error = cts.IsCancellationRequested ? Labels.CancelledDownload : Labels.NetworkError; }
        catch (HttpRequestException) { error = Labels.NetworkError; }
        catch (Exception ex) { error = ex.Message; }
        finally
        {
            download = null;
            Tabs.IsEnabled = Catalog.IsEnabled = true;
            Cancel.Content = Labels.Cancel;
            Footer.Text = "CUDA  ·  FP16";
            DownloadProgress.Visibility = Visibility.Collapsed;
            UpdateAction();
            Warning.Text = error;
            if (closeAfterCancel) Close();
        }
        return false;
    }
}
