using GymManagmentSystem.BLL.Common;
using static GymManagementSystem.BLL.Services.Attachment.Classes.AttachmentService;

namespace GymManagementSystem.BLL.Services.Attachment.Interfaces
{
    public interface IAttachmentService
    {
        Task<Result<string?>> UploadAsync(Stream fileStream, string fileName, string FolderName);
        Result DeleteAsync(string fileName, string FolderName);
        Result<FileResponse?> GetFile(string fileName, string folderName);
    }
}
