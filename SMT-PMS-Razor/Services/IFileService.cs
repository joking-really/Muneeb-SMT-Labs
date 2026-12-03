namespace AxovionPMS.Services;

public interface IFileService
{
    Task<(bool Ok, string? Error, string? RelativePath)> SaveProductImageAsync(IFormFile? file);
    void DeleteImage(string? relativePath);
}
