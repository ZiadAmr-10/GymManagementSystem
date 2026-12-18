using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Attachment.Interfaces
{
    public interface IAttachmentService
    {
        Task<Result<string?>> UploadAsync(Stream fileStream, string fileName, string FolderName);
    }
}
