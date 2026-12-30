using System.ComponentModel;
using Spectre.Console.Cli;

namespace RunPi.Commands;

public sealed class StartOptions : CommandSettings
{
    [CommandOption("--from")]
    [Description("Which branch to use as base; defaults to main/master")]
    public string? BaseBranch { get; set; }

    [CommandOption("--repository")]
    [Description("Path to the repository to use; defaults to the current directory")]
    public string Repository { get; set; } = Environment.CurrentDirectory;

    [CommandArgument(1, "<branch>")]
    [Description("Name of the branch to create")]
    public required string BranchName { get; set; }
}

public sealed class Start(SessionManager sessionManager) : AsyncCommand<StartOptions>
{
    private static readonly string[] defaultBranchNames = ["main", "master"];

    public override async Task<int> ExecuteAsync(CommandContext context, StartOptions settings, CancellationToken cancellationToken)
    {
        var baseBranch = await DetermineBaseBranchAsync(settings, cancellationToken);
        var sessionId = await sessionManager.CreateAsync(settings.Repository, baseBranch, settings.BranchName, cancellationToken);

        await sessionManager.RunSessionAsync(sessionId, cancellationToken);

        Console.WriteLine($"To continue, execute: runpi continue {sessionId}");
        return 0;
    }

    private static async Task<string> DetermineBaseBranchAsync(StartOptions settings, CancellationToken cancellationToken)
    {
        if (settings.BaseBranch is not null)
        {
            return settings.BaseBranch;
        }

        if (settings.BaseBranch is null)
        {
            foreach (var branch in defaultBranchNames)
            {
                if (await Git.BranchExists(settings.Repository, branch, cancellationToken))
                {
                    return branch;
                }
            }
        }

        throw new InvalidOperationException("Cannot determine base branch for worktree; pass one explicitly.");
    }
}
