using System.Diagnostics;
using System.Net.Http;
using NexCodeSales.Data;

namespace NexCodeSales;

internal sealed class LocalApiHost : IDisposable
{
    private static readonly Uri HealthUri = new("http://localhost:5080/api/health");
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMilliseconds(700) };
    private Process? _process;

    internal async Task<bool> StartAsync()
    {
        if (await IsHealthyAsync()) return true;

        var apiPath = Path.Combine(AppContext.BaseDirectory, "api", "NexCodeSales.Api.exe");
        if (!File.Exists(apiPath)) return false;

        var start = new ProcessStartInfo
        {
            FileName = apiPath,
            Arguments = "--urls http://localhost:5080",
            WorkingDirectory = Path.GetDirectoryName(apiPath)!,
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        };
        start.Environment["NEXCODE_SQLSERVER"] = Database.ConnectionString;
        _process = Process.Start(start);

        for (var attempt = 0; attempt < 30; attempt++)
        {
            if (_process is null || _process.HasExited) return false;
            if (await IsHealthyAsync()) return true;
            await Task.Delay(300);
        }
        return false;
    }

    internal async Task<bool> RestartAsync()
    {
        StopOwnedProcess();
        return await StartAsync();
    }

    private static async Task<bool> IsHealthyAsync()
    {
        try
        {
            using var response = await Http.GetAsync(HealthUri);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException) { return false; }
        catch (TaskCanceledException) { return false; }
    }

    private void StopOwnedProcess()
    {
        if (_process is null) return;
        try
        {
            if (!_process.HasExited) _process.Kill(entireProcessTree: true);
        }
        catch (InvalidOperationException) { }
        catch (System.ComponentModel.Win32Exception) { }
        _process.Dispose();
        _process = null;
    }

    public void Dispose() => StopOwnedProcess();
}
