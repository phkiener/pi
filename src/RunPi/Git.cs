using System.Diagnostics;

namespace RunPi;

public static class Git
{
    private static string? gitExecutablePath;

    public static async Task<bool> BranchExists(string repository, string branchName, CancellationToken cancellationToken = default)
    {
        var executable = await FindGitAsync(cancellationToken);
        var result = await Process.RunAsync(executable, ["-C", repository, "rev-parse", "--verify", branchName], silent: true, cancellationToken);

        return result.ExitCode is 0;
    }

    public static async Task CreateWorktreeAsync(
        string repository,
        string baseBranch,
        string branchName,
        string path,
        CancellationToken cancellationToken = default)
    {
        var executable = await FindGitAsync(cancellationToken);
        var result = await Process.RunAndCaptureTextAsync(executable, ["-C", repository, "worktree", "add", "-b", branchName, path, baseBranch], cancellationToken);

        if (result.ExitStatus.ExitCode is not 0)
        {
            throw new InvalidOperationException($"Failed to create worktree: {result.StandardError}.");
        }
    }

    private static async Task<string> FindGitAsync(CancellationToken cancellationToken = default)
    {
        if (gitExecutablePath is not null)
        {
            return gitExecutablePath;
        }

        var result = await Process.RunAndCaptureTextAsync("/usr/bin/env", ["which", "git"], cancellationToken);
        if (result.ExitStatus.ExitCode is not 0)
        {
            throw new InvalidOperationException("Could not find git by probing 'which'. I can't work like this!");
        }

        gitExecutablePath = result.StandardOutput.Trim();
        return gitExecutablePath;
    }
}
