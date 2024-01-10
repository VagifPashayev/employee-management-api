using EmployeeManagement.Contracts;
using EmployeeManagement.Services.abstracts;

namespace EmployeeManagement.Services.Concretes;

public class ServerFileService : IFileService
{
    public string Upload(IFormFile file, string path)
    {
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var fullPath = Path.Combine(path, uniqueFileName);

        using var fileStream = new FileStream(fullPath, FileMode.Create);
        file.CopyTo(fileStream);

        return uniqueFileName;
    }

    public string Upload(IFormFile file, CustomUploadDirectories uploadDirectory)
    {
        var path = GetStaticFilesDirectory(uploadDirectory);

        return Upload(file, path);
    }

    public void Remove(CustomUploadDirectories uploadDirectory, string fileName)
    {
        string fullPath = GetStaticFilesDirectory(uploadDirectory, fileName);
        if (File.Exists(fullPath)) { File.Delete(fullPath); }
    }

    public string GetStaticFilesDirectory(CustomUploadDirectories uploadDirectory)
    {
        return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "images", uploadDirectory.ToString());
    }

    public string GetStaticFilesDirectory(CustomUploadDirectories uploadDirectory, string fileName)
    {
        return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "images", uploadDirectory.ToString(), fileName);
    }

    public string GetStaticFilesUrl(CustomUploadDirectories uploadDirectory, string fileName)
    {
        return $"/uploads/images/{uploadDirectory}/{fileName}";
    }
}