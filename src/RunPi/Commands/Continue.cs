using System.ComponentModel;
using Spectre.Console.Cli;

namespace RunPi.Commands;

public sealed class ContinueOptions : CommandSettings
{
    [CommandArgument(0, "<session>")]
    [Description("The identifier for the session to continue")]
    public required string SessionId { get; set; }
}

public sealed class Continue : AsyncCommand<ContinueOptions>
{
    public override Task<int> ExecuteAsync(CommandContext context, ContinueOptions settings, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
