namespace RunPi;

public readonly record struct SessionId(Guid Value)
{
    public static SessionId Create() => new(Guid.NewGuid());

    public override string ToString() => this;

    public static implicit operator string(SessionId id) => id.Value.ToString("N");
}

public sealed class SessionManager
{
    private static readonly string baseSessionPath = Path.Combine(Path.GetTempPath(), "runpi");

    public async Task<SessionId> CreateAsync(string repositoryPath, string baseBranch, string branchName, CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(repositoryPath))
        {
            throw new ArgumentException($"The path {repositoryPath} was not found.");
        }

        if (!await Git.BranchExists(repositoryPath, baseBranch, cancellationToken))
        {
            throw new ArgumentException($"The base branch {baseBranch} was not found.");
        }

        if (await Git.BranchExists(repositoryPath, branchName, cancellationToken))
        {
            throw new ArgumentException($"The branch {branchName} already exists, I won't create a new worktree.");
        }

        var sessionId = SessionId.Create();
        Directory.CreateDirectory(baseSessionPath);

        var worktreePath = Path.Combine(baseSessionPath, sessionId);
        await Git.CreateWorktreeAsync(repositoryPath, baseBranch, branchName, worktreePath, cancellationToken);

        return sessionId;
    }

    public Task<string?> GetPathAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        _ = cancellationToken;

        var expectedPath = Path.Combine(baseSessionPath, sessionId);
        if (Directory.Exists(expectedPath))
        {
            return Task.FromResult<string?>(expectedPath);
        }

        return Task.FromResult<string?>(null);
    }
}
