using GymManagementSystem.BLL.Services.Attachment.Interfaces;
using GymManagmentSystem.BLL.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymManagementSystem.BLL.Services.Attachment.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly ILogger<AttachmentService> logger;
        private readonly IWebHostEnvironment _env;
        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment _env)
        {
            this.logger = logger;
            this._env = _env;
        }

        public async Task<Result<string?>> UploadAsync(Stream fileStream, string fileName, string FolderName)
        {
            if (fileStream == null || !fileStream.CanRead)
            {
                logger.LogWarning("File Rejected : Stream is null or not readable. FileName: {FileName}", fileName);
                return Result<string?>.Fail("File Not Found");
            }
            if (fileStream.Length == 0)
            {
                logger.LogWarning("File Rejected : File is empty. FileName: {FileName}", fileName);
                return Result<string?>.Fail("File Is Empty");
            }
            var extention = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(extention))
            {
                logger.LogWarning($"File Rejected : Extension Not Allowed '{extention}'. FileName: {fileName}");
                return Result<string?>.Fail("File Extension Not Allowed");
            }

            var uplodedFolder = Path.Combine(_env.ContentRootPath, FolderName);
            Directory.CreateDirectory(uplodedFolder);

            var storedFileName = $"{Guid.NewGuid()}{extention}";
            var filePath = Path.Combine(uplodedFolder, storedFileName);

            try
            {
                var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs);
                return Result<string?>.OK(storedFileName);
            }
            catch
            {
                logger.LogError($"Faild to upload file {fileName}");
                return Result<string?>.Fail("Internal Server Error");
            }
        }

        public Result DeleteAsync(string fileName, string FolderName)
        {
            try
            {
                var fullPath = Path.Combine(_env.ContentRootPath, FolderName, fileName);

                if (!File.Exists(fullPath))
                {
                    logger.LogWarning($"File {fileName} was not found in folder {FolderName}");
                    return Result.Fail($"File '{fileName}' was not found in '{FolderName}'.");
                }

                File.Delete(fullPath);

                logger.LogInformation($"File {fileName} was deleted successfully from folder {FolderName}");
                return Result.OK();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to delete file {fileName} from folder {FolderName}");
                return Result.Fail("An error occurred while deleting the file.");
            }
        }
        public record FileResponse(Stream Stream, string ContentType);
        public  Result<FileResponse?> GetFile(string fileName, string folderName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                {
                    logger.LogWarning("File name or folder name is empty");
                    return Result<FileResponse?>.Fail("File name and folder name are required.");
                }

                var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);

                if (!File.Exists(fullPath))
                {
                    logger.LogWarning("File {FileName} was not found in folder {FolderName}", fileName, folderName);
                    return Result<FileResponse?>.Fail($"File '{fileName}' was not found in '{folderName}'.");
                }
                var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

                var extension = Path.GetExtension(fullPath).ToLowerInvariant();

                var contentType = extension switch
                {
                    ".png" => "image/png",
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".gif" => "image/gif",
                    _ => "application/octet-stream"
                };

                logger.LogInformation("File {FileName} was read successfully from folder {FolderName}", fileName, folderName);
                return Result<FileResponse?>.OK(new FileResponse(stream, contentType));
            }
            catch (Exception ex)
            {
                {
                    logger.LogError(ex, "Failed to read file {FileName} from folder {FolderName}", fileName, folderName);
                    return Result<FileResponse?>.Fail("An error occurred while reading the file.");
                }
            }
        }
    }
}
