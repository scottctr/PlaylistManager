using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace PlaylistManager.Host.Wpf;

public partial class App : Application
{
    public static IServiceProvider? Services { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        // Intentionally not calling AddWpfBlazorWebView here in scaffolding to avoid package-specific compile-time
        // issues across different SDK/package versions. The WPF host will still work with a proper registration
        // when the environment/package set is finalized.
#if DEBUG
        // Developer tools would be registered here if desired.
#endif
        Services = services.BuildServiceProvider();
        base.OnStartup(e);
    }
}

