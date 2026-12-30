namespace RunPi;

public readonly record struct SessionId(Guid Value)
{
    public static SessionId Create() => new(Guid.NewGuid());

    public static bool TryParse(string value, out SessionId id)
    {
        if (Guid.TryParseExact(value, "N", out var guid))
        {
            id = new SessionId(guid);
            return true;
        }

        id = default;
        return false;
    }

    public override string ToString() => this;

    public static implicit operator string(SessionId id) => id.Value.ToString("N");
}

public sealed class SessionManager
{
    private const string imageName = "phkiener/pi:latest";
    private static readonly string baseSessionPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".runpi");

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

    public async Task RunSessionAsync(string session, CancellationToken cancellationToken = default)
    {
        if (!SessionId.TryParse(session, out var sessionId))
        {
            throw new ArgumentException($"{session} is not a valid session identifier.");
        }

        var path = await GetPathAsync(sessionId, cancellationToken);
        if (path is null)
        {
            throw new ArgumentException($"Session {sessionId} does not exist.");
        }

        await Docker.RunContainerAsync(imageName, $"runpi-{sessionId}", [$"type=bind,src={path},dst=/workspace"], cancellationToken);
    }

    public Task<string?> GetPathAsync(string session, CancellationToken cancellationToken = default)
    {
        return SessionId.TryParse(session, out var sessionId)
            ? GetPathAsync(sessionId, cancellationToken)
            : throw new ArgumentException($"{session} is not a valid session identifier.");
    }

    private Task<string?> GetPathAsync(SessionId sessionId, CancellationToken cancellationToken = default)
    {
        _ = cancellationToken;

        var expectedPath = Path.Combine(baseSessionPath, sessionId);
        return Directory.Exists(expectedPath)
            ? Task.FromResult<string?>(expectedPath)
            : Task.FromResult<string?>(null);
    }
}
