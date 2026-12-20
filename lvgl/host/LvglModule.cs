using System.Runtime.CompilerServices;
using CSConfig.Hardware;
using CSConfig.NuttX;
using CSConfig.NuttX.Families;

namespace LVGL;

/// <summary>
/// LVGL graphics library service module node for unified resource-tree instantiation:
/// <c>new Lvgl(kernel, display, touch)</c>.
/// </summary>
[CSConfigModule("LVGL.lvgl")]
public sealed record Lvgl : IServiceModuleNode
{
    public Lvgl(
        NuttXKernel kernel,
        IDisplayNode display,
        IInputNode? touch = null,
        [CallerFilePath] string callerFile = "",
        [CallerMemberName] string callerMember = "")
    {
        ArgumentNullException.ThrowIfNull(kernel);
        ArgumentNullException.ThrowIfNull(display);
        Kernel = kernel;
        Display = display;
        Touch = touch;
        Source = string.IsNullOrWhiteSpace(callerFile)
            ? null
            : new SourceRef(callerFile, string.IsNullOrWhiteSpace(callerMember) ? nameof(Lvgl) : callerMember);
    }

    public NuttXKernel Kernel { get; }
    IKernelModuleNode IServiceModuleNode.Kernel => Kernel;
    public IDisplayNode Display { get; }
    public IInputNode? Touch { get; }
    public IEnumerable<IDeviceNode> ReferencedDevices => Touch is null ? [Display] : [Display, Touch];
    public string ModuleId => "LVGL.lvgl";
    public SourceRef? Source { get; }
}
