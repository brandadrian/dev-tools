namespace DevTools.KubeConfigMergeCommand;

using Microsoft.Extensions.DependencyInjection;
using Services;
using System.CommandLine;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKubeConfigMerge(this IServiceCollection services)
    {
        return services
            .AddSingleton<IKubeConfigMergeService, KubeConfigMergeService>()
            .AddSingleton<KubeConfigMergeCommandProcessor>()
            .AddSingleton<Command, Commands.KubeConfigMergeCommand>();
    }
}
