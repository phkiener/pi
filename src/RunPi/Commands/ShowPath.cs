using System.ComponentModel;
using Spectre.Console.Cli;

namespace RunPi.Commands;

public sealed class ShowPathOptions : CommandSettings
{
    [CommandArgument(0, "<session>")]
    [Description("The identifier for the session for which to show the path")]
    public required string SessionId { get; set; }
}

public sealed class ShowPath(SessionManager sessionManager) : AsyncCommand<ShowPathOptions>
{
    public override async Task<int> ExecuteAsync(CommandContext context, ShowPathOptions settings, CancellationToken cancellationToken)
    {
        var path = await sessionManager.GetPathAsync(settings.SessionId, cancellationToken);
        if (path is null)
        {
            Console.WriteLine($"Session {settings.SessionId} was not found.");
            return 255;
        }

        Console.WriteLine(path);
        return 0;
    }
}
