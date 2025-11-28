using GymManagementBLL.Services.AttachmentService;
using Microsoft.AspNetCore.Http;

public class AttachmentService : IAttachmentService
{
    private readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
    private readonly long maxFileSize = 5 * 1024 * 1024; // 5MB
    private readonly string _rootPath;

    public AttachmentService(string rootPath)
    {
        _rootPath = rootPath;
    }

    public string? Upload(string folderName, IFormFile file)
    {
        if (folderName is null || file is null || file.Length == 0 || file.Length > maxFileSize)
            return null;

        var extension = Path.GetExtension(file.FileName);
        if (!allowedExtensions.Contains(extension)) return null;

        var folderPath = Path.Combine(_rootPath, "images", folderName);
        
        Directory.CreateDirectory(folderPath); 

        var fileName = Guid.NewGuid() + extension;
        var filePath = Path.Combine(folderPath, fileName);

        using var fileStream = new FileStream(filePath, FileMode.Create);
        file.CopyTo(fileStream);

        return fileName;
    }

    public bool Delete(string fileName, string folderName)
    {
        if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

        var fullPath = Path.Combine(_rootPath, "images", folderName, fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return true;
        }
        return false;
    }
}
