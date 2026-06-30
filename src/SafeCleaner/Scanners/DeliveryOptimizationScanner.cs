using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class DeliveryOptimizationScanner : BaseFolderScanner
{
    public DeliveryOptimizationScanner(ILogger<DeliveryOptimizationScanner> logger) : base(logger) { }

    public override string CategoryId => "delivery_optimization";
    public override string CategoryName => "Delivery Optimization Cache";
    public override string IconGlyph => "\uE896";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            "ServiceProfiles", "NetworkService", "AppData", "Local",
            "Microsoft", "Windows", "DeliveryOptimization", "Cache");
    }
}
