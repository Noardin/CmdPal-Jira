using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using Jira.Helpers;

namespace Jira.Services;

internal sealed class OpenCodeRuntimeService : IOpenCodeRuntimeService, IDisposable
{
    private readonly ISettingsOptions _settings;
    private readonly object _lock = new();
    private Process? _serverProcess;
    private bool _initialized;

    public OpenCodeRuntimeService(ISettingsOptions settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public bool IsAvailable { get; private set; }

    public void Initialize()
    {
        lock (_lock)
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            if (!IsCliAccessible())
            {
                IsAvailable = false;
                return;
            }

            if (!TryGetHostAndPort(out var host, out var port))
            {
                IsAvailable = false;
                return;
            }

            IsAvailable = TryStartServer(host, port, out _serverProcess);
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            if (_serverProcess is null)
            {
                return;
            }

            try
            {
                if (!_serverProcess.HasExited)
                {
                    _serverProcess.Kill(true);
                    _serverProcess.WaitForExit(2000);
                }
            }
            catch
            {
            }
            finally
            {
                _serverProcess.Dispose();
                _serverProcess = null;
            }
        }
    }

    private bool IsCliAccessible()
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "opencode-cli",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                },
            };

            process.StartInfo.ArgumentList.Add("--version");

            if (!process.Start())
            {
                return false;
            }

            if (!process.WaitForExit(3000))
            {
                process.Kill(true);
                return false;
            }

            return process.ExitCode == 0;
        }
        catch (Win32Exception)
        {
            return false;
        }
        catch
        {
            return false;
        }
    }

    private bool TryStartServer(string host, int port, out Process? process)
    {
        process = null;

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "opencode-cli",
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            startInfo.ArgumentList.Add("--hostname");
            startInfo.ArgumentList.Add(host);
            startInfo.ArgumentList.Add("--port");
            startInfo.ArgumentList.Add(port.ToString(CultureInfo.InvariantCulture));

            var startedProcess = Process.Start(startInfo);
            if (startedProcess is null)
            {
                return false;
            }

            if (startedProcess.WaitForExit(1000))
            {
                startedProcess.Dispose();
                return false;
            }

            process = startedProcess;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private bool TryGetHostAndPort(out string host, out int port)
    {
        host = _settings.OpenCodeServerHost?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(host))
        {
            port = 0;
            return false;
        }

        var rawPort = _settings.OpenCodeServerPort?.Trim();
        if (!int.TryParse(rawPort, NumberStyles.None, CultureInfo.InvariantCulture, out port) || port < 1 || port > 65535)
        {
            port = 0;
            return false;
        }

        return true;
    }
}
