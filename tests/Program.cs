using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using Dyktuj;

static void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
    Console.WriteLine("OK " + description);
}

static ModelSpec? Suggest(int mib, int major = 8) =>
    new CudaGpu("Test", (ulong)mib * 1024 * 1024, major).Recommendation;
Check(Suggest(8192, 6) == null && Suggest(512) == null, "unsupported devices");
Check(Suggest(1024) == ModelSpec.Tiny && Suggest(2000) == ModelSpec.Base, "low VRAM");
Check(Suggest(4096) == ModelSpec.Small && Suggest(6000) == ModelSpec.Turbo, "recommendations");
foreach (var entry in ModelSpec.All)
{
    Check(entry.Files.All(f => f.Bytes > 0 && Convert.FromHexString(f.Sha256).Length == 32)
        && entry.Revision.Length == 40 && entry.Files.Any(f => f.Name == "model.bin"), entry.Name + " manifest");
}

var home = Directory.CreateTempSubdirectory("dyktuj-download-test-");
try
{
    var content = new byte[] { 1, 2, 3 };
    var hash = Convert.ToHexString(SHA256.HashData(content));
    var model = new ModelSpec("Test", "sample/test", "revision",
        new("config.json", 3, hash), new("model.bin", 3, hash));
    var target = Path.Combine(home.FullName, "Modele", "test");
    var progress = new Counter();
    async Task Run(byte[] last, CancellationTokenSource? cancel = null)
    {
        using var http = new HttpClient(new Handler(request =>
        {
            var url = request.RequestUri!.AbsoluteUri;
            if (!url.StartsWith("https://huggingface.co/sample/test/resolve/revision/")) throw new Exception("URL");
            if (Directory.Exists(target)) throw new Exception("Incomplete model visible or existing model overwritten");
            if (url.EndsWith("model.bin")) cancel?.Cancel();
            return new(HttpStatusCode.OK) { Content = new ByteArrayContent(url.EndsWith("model.bin") ? last : content) };
        }));
        await ModelDownload.Install(model, home.FullName, Strings.For("en"), progress,
            cancel?.Token ?? CancellationToken.None, http);
    }

    bool Clean() => !Directory.Exists(target) && !home.EnumerateDirectories(".download-*").Any();
    foreach (byte[] bad in new byte[][] { [1, 2], [1, 2, 4], [1, 2, 3, 4] })
    {
        try { await Run(bad); throw new Exception("Invalid download published"); }
        catch (InvalidDataException) { Check(Clean(), "bad length or SHA-256 rejected and cleaned up"); }
    }
    using var cts = new CancellationTokenSource();
    try { await Run(content, cts); throw new Exception("Cancellation ignored"); }
    catch (OperationCanceledException) { Check(Clean(), "cancellation during the second file"); }

    await Run(content);
    var file = Path.Combine(target, "model.bin");
    Check(File.ReadAllBytes(file).SequenceEqual(content) && progress.Bytes == model.Bytes, "atomic publication and progress");
    try { await Run(content); throw new Exception("Overwrite"); }
    catch (IOException) { Check(File.ReadAllBytes(file).SequenceEqual(content), "preserve existing folder"); }
}
finally { home.Delete(true); }

sealed class Counter : IProgress<long>
{
    public long Bytes { get; private set; }
    public void Report(long bytes) => Bytes = bytes;
}

sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
        Task.FromResult(respond(request));
}
