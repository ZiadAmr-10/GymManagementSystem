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
            var filePath=Path.Combine(uplodedFolder, storedFileName);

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
    }
}
