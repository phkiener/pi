using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using RunPi;
using RunPi.Commands;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<SessionManager>();
using var registrar = new DependencyInjectionRegistrar(services);

var app = new CommandApp(registrar);
app.Configure(static c => c.SetApplicationName("runpi"));
app.Configure(static c => c.SetApplicationCulture(CultureInfo.InvariantCulture));
app.Configure(static c => c.UseAssemblyInformationalVersion());
app.Configure(static c => c.HideOptionDefaultValues());
app.Configure(static c => c.CaseSensitivity(CaseSensitivity.None));

app.Configure(static c => c.AddCommand<Start>("start").WithAlias("new").WithDescription("Run a new session"));
app.Configure(static c => c.AddCommand<Continue>("continue").WithDescription("Continue an existing session"));
app.Configure(static c => c.AddCommand<ShowPath>("show-path").WithAlias("path").WithDescription("Show the path for an existing session"));

if (Environment.GetEnvironmentVariable("DEBUG") is not null)
{
    app.Configure(static c => c.PropagateExceptions());
}

return await app.RunAsync(args);
