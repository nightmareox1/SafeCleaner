using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class DirectXShaderScanner : BaseFolderScanner
{
    public DirectXShaderScanner(ILogger<DirectXShaderScanner> logger) : base(logger) { }

    public override string CategoryId => "directx_shader";
    public override string CategoryName => "DirectX Shader Cache";
    public override string IconGlyph => "\uE7F8";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "D3DSCache");
    }
}
