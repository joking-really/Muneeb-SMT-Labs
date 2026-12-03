namespace AxovionPMS.Services;

public sealed class FileService : IFileService
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"
    };

    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env) => _env = env;

    public async Task<(bool Ok, string? Error, string? RelativePath)> SaveProductImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return (true, null, null);
        }
        if (file.Length > MaxBytes)
        {
            return (false, "Image exceeds 5 MB limit.", null);
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExt.Contains(ext))
        {
            return (false, "Allowed formats: JPG, PNG, WEBP, GIF, SVG.", null);
        }

        var dir = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var full = Path.Combine(dir, fileName);

        await using var stream = new FileStream(full, FileMode.Create);
        await file.CopyToAsync(stream);
        return (true, null, $"/images/products/{fileName}");
    }

    public void DeleteImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        var name = Path.GetFileName(relativePath);
        if (!Guid.TryParse(Path.GetFileNameWithoutExtension(name), out _))
        {
            return; // Keep seeded SVG illustrations untouched
        }
        var full = Path.Combine(_env.WebRootPath, "images", "products", name);
        if (File.Exists(full)) File.Delete(full);
    }
}
