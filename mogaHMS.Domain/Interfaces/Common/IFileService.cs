using Microsoft.AspNetCore.Http;

namespace mogaHMS.Domain.Interfaces.Common;

public interface IFileService
{
    Task<string> UploadFileAsync(IFormFile file, string folderName);
    Task DeleteFileAsync(string fileUrl);
}
