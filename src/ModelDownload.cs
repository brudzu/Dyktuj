using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Dyktuj;

internal static class ModelDownload
{
    static readonly HttpClient Client = new(new HttpClientHandler { UseCookies = false })
    {
        Timeout = TimeSpan.FromSeconds(60),
        DefaultRequestHeaders = { { "User-Agent", "Dyktuj/1.1" } }
    };

    internal static async Task<string> Install(ModelSpec spec, string home, Strings text,
        IProgress<long> progress, CancellationToken token, HttpClient? client = null)
    {
        string models = Path.Combine(home, "Modele");
        string target = Path.Combine(models, spec.DirectoryName);
        if (Directory.Exists(target)) throw new IOException(text.ModelConflict(target));
        Directory.CreateDirectory(models);
        if (new DriveInfo(Path.GetPathRoot(models)!).AvailableFreeSpace < spec.Bytes + 32 * 1024 * 1024)
            throw new IOException(text.DiskFull);

        // Stay on the same volume for atomic publication, outside the folder scanned for models.
        string staging = Path.Combine(home, ".download-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try
        {
            long total = 0;
            var elapsed = Stopwatch.StartNew();
            byte[] buffer = new byte[128 * 1024];
            foreach (var file in spec.Files)
            {
                string url = $"https://huggingface.co/{spec.Repository}/resolve/{spec.Revision}/{file.Name}";
                using var response = await (client ?? Client).GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                if (response.Content.Headers.ContentLength is long length && length != file.Bytes)
                    throw new InvalidDataException(text.InvalidDownload);
                using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                using var input = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
                using var output = new FileStream(Path.Combine(staging, file.Name), FileMode.CreateNew,
                    FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous);
                using var inactivity = CancellationTokenSource.CreateLinkedTokenSource(token);
                long received = 0;
                while (true)
                {
                    inactivity.CancelAfter(TimeSpan.FromSeconds(45));
                    int count = await input.ReadAsync(buffer, inactivity.Token).ConfigureAwait(false);
                    if (count == 0) break;
                    received += count;
                    if (received > file.Bytes) throw new InvalidDataException(text.InvalidDownload);
                    hash.AppendData(buffer, 0, count);
                    await output.WriteAsync(buffer.AsMemory(0, count), token).ConfigureAwait(false);
                    if (elapsed.ElapsedMilliseconds >= 100)
                    {
                        progress.Report(total + received);
                        elapsed.Restart();
                    }
                }
                if (received != file.Bytes || !Convert.ToHexString(hash.GetHashAndReset()).Equals(file.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException(text.InvalidDownload);
                total += received;
            }
            token.ThrowIfCancellationRequested();
            Directory.Move(staging, target);
            progress.Report(total);
            return target;
        }
        finally
        {
            try { if (Directory.Exists(staging)) Directory.Delete(staging, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
