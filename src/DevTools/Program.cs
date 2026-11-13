using DevTools;
using DevTools.Base64Command;
using DevTools.EnvCheckCommand;
using DevTools.GitRepositoriesCommand;
using DevTools.IdGeneratorCommand;
using DevTools.KubeConfigMergeCommand;
using DevTools.TextTransformCommand;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection()
    .AddEnvCheck()
    .AddIdGenerator()
    .AddBase64()
    .AddGitRepositories()
    .AddTextTransform()
    .AddKubeConfigMerge()
    .AddSingleton<Cli>();

var provider = services.BuildServiceProvider();
var cli = provider.GetRequiredService<Cli>();

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    Console.WriteLine("Cancelling...");
    cts.Cancel();
    e.Cancel = true;
};

return await cli.ExecuteAsync(args, cts.Token);
