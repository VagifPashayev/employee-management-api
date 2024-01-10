using EmployeeManagement.Contracts;

namespace EmployeeManagement.Services.abstracts
{
    public interface IFileService
    {
        string Upload(IFormFile file, string path);
        string Upload(IFormFile file, CustomUploadDirectories uploadDirectory);
        void Remove(CustomUploadDirectories uploadDirectory, string fileName);
        string GetStaticFilesDirectory(CustomUploadDirectories uploadDirectory);
        string GetStaticFilesDirectory(CustomUploadDirectories uploadDirectory, string fileName);
        string GetStaticFilesUrl(CustomUploadDirectories uploadDirectory, string fileName);
    }
}
