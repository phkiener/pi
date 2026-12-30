using System.Diagnostics;

namespace RunPi;

public static class Docker
{
    private static string? dockerExecutablePath;

    public static async Task RunContainerAsync(
        string image,
        string name,
        string[] mounts,
        CancellationToken cancellationToken = default)
    {
        var executable = await FindDockerAsync(cancellationToken);
        await Process.RunAsync(executable, ["run", "--rm", "-it", "--name", name, ..mounts.SelectMany(m => new[] { "--mount", m }), image], cancellationToken: cancellationToken);
    }

    private static async Task<string> FindDockerAsync(CancellationToken cancellationToken = default)
    {
        if (dockerExecutablePath is not null)
        {
            return dockerExecutablePath;
        }

        var result = await Process.RunAndCaptureTextAsync("/usr/bin/env", ["which", "docker"], cancellationToken);
        if (result.ExitStatus.ExitCode is not 0)
        {
            throw new InvalidOperationException("Could not find docker by probing 'which'. I can't work like this!");
        }

        dockerExecutablePath = result.StandardOutput.Trim();
        return dockerExecutablePath;
    }
}
