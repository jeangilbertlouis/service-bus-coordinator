using Avalonia;
using ServiceBusCoordinator.App.Services;

namespace ServiceBusCoordinator.App;

internal static class Program
{
    /// <summary>
    /// Overrides how the window is drawn on Linux: <c>vulkan</c>, <c>glx</c>, <c>egl</c> or <c>software</c>. A way out
    /// when a graphics driver misbehaves.
    /// </summary>
    public const string RenderingVariable = "SBC_RENDERING";

    [STAThread]
    public static void Main(string[] args)
    {
        UpdateService.CleanUpPreviousUpdate();
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new X11PlatformOptions
            {
                RenderingMode = LinuxRenderingModes(
                    Environment.GetEnvironmentVariable(RenderingVariable), File.Exists("/proc/driver/nvidia/version")),
            })
            .WithInterFont()
            .LogToTrace();

    /// <summary>
    /// The renderers to try on Linux, in order; each falls back to the next if it can't start. With NVIDIA's own
    /// driver (580 under XWayland, at least), OpenGL aborts or crashes the process after a few hundred window resizes,
    /// through GLX and EGL alike, while Vulkan on the same GPU doesn't, so Vulkan goes first there. Other drivers
    /// keep Avalonia's usual order.
    /// </summary>
    internal static X11RenderingMode[] LinuxRenderingModes(string? choice, bool nvidiaDriver) => choice?.Trim().ToLowerInvariant() switch
    {
        "vulkan" => [X11RenderingMode.Vulkan, X11RenderingMode.Software],
        "glx" => [X11RenderingMode.Glx, X11RenderingMode.Software],
        "egl" => [X11RenderingMode.Egl, X11RenderingMode.Software],
        "software" => [X11RenderingMode.Software],
        _ when nvidiaDriver => [X11RenderingMode.Vulkan, X11RenderingMode.Glx, X11RenderingMode.Software],
        _ => [X11RenderingMode.Glx, X11RenderingMode.Software],
    };
}
