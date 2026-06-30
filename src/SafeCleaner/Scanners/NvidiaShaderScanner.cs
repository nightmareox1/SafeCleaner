using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class NvidiaShaderScanner : BaseFolderScanner
{
    public NvidiaShaderScanner(ILogger<NvidiaShaderScanner> logger) : base(logger) { }

    public override string CategoryId => "nvidia_shader";
    public override string CategoryName => "NVIDIA Shader Cache";
    public override string IconGlyph => "\uE7F8";

    protected override IEnumerable<string> GetTargetPaths()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        yield return Path.Combine(localAppData, "NVIDIA", "DXCache");
        yield return Path.Combine(localAppData, "NVIDIA", "GLCache");
    }
}
