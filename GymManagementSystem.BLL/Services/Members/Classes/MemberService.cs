using GymManagementSystem.BLL.Services.Attachment.Interfaces;
using GymManagementSystem.BLL.Services.Members.Intefaces;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Members.Classes;

public class MemberService : IMemberService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAttachmentService attachmentService;
    public MemberService(IUnitOfWork unitOfWork, IAttachmentService attachmentService)
    {
        _unitOfWork = unitOfWork;
        this.attachmentService = attachmentService;
    }

    public async Task<Result> AddMemberAsync(CreateMemberViewModel model)
    {
        try
        {
            var PhotoName = await attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(),model.PhotoFile.FileName,"MemberPhotos");
            var member = new Member()
            {
                Photo = PhotoName.Value,
                Name = model.Name,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth.Value,
                Gender = model.Gender,
                Phone = model.Phone,
                Address = new Address()
                {
                    Street = model.Street,
                    City = model.City,
                    BuildingNumber = model.BuildNumber
                },
                HealthRecord = new HealthRecord()
                {
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Height = model.HealthRecordViewModel.Height,
                    Weight = model.HealthRecordViewModel.Weight,
                    Note = model.HealthRecordViewModel.Note,
                }

            };

            await _unitOfWork.memberRepository.AddAsync(member);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if(result)
                  return Result.OK();
            return Result.Fail("Failed to add member");
        }
        catch
        {
            return Result.Fail("Internal Server error");
        }
   }
    

    public async Task<Result<IEnumerable<MemberViewModel>>> GetMembersAsync()
    {
        try
        {
            var members = await _unitOfWork.memberRepository.GetAllAsync();
            var mappedMembers = members.Select(x => new MemberViewModel()
            {
                id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Gender = x.Gender.ToString(),
                Photo = x.Photo,
            }).ToList(); // Forces immediate execution of the projection inside the try block.

            return Result<IEnumerable<MemberViewModel>>.OK(mappedMembers);
        }
        catch
        {
            return Result<IEnumerable<MemberViewModel>>.Fail("Internal Server Error");
        }
      
    }

    public async Task<Result<MemberDetailsViewModel?>> GetMemberAsync(int? Id)
    {
        try
        {
            if (Id == null || Id.Value == 0)
                return Result<MemberDetailsViewModel>.Fail("Invalid Id");

            var member = await _unitOfWork.memberRepository.GetMemberWithRelatedDataAsync(Id.Value);

            if (member == null)
                return Result<MemberDetailsViewModel>.NotFound("Not found member");

            var model = new MemberDetailsViewModel()
            {   Id = member.Id,
                Email = member.Email,
                Gender = member.Gender.ToString(),
                Name = member.Name,
                Phone = member.Phone,
                Photo = member.Photo,
                Address = $"{member.Address?.BuildingNumber} - {member.Address?.Street} - {member.Address?.City}",
                DateOfBirth = member.DateOfBirth.ToString("d/MM/yyyy"),
                MemberShipStartDate = member.MemberShips.Where(x => x.IsActive).Select(x => x.CreatedAt.ToString("d/MM/yyyy")).FirstOrDefault(),
                MemberShipEndDate = member.MemberShips.Where(x => x.IsActive).Select(x => x.EndDate.ToString("d/MM/yyyy")).FirstOrDefault(),
                PlanName = member.MemberShips.Where(x => x.IsActive).Select(x => x.Plan.Name).FirstOrDefault()
            };
            return Result<MemberDetailsViewModel>.OK(model);
        }
        catch
        {
            return Result<MemberDetailsViewModel>.Fail("Internal server error");
        }
    }

    public async Task<Result<HealthRecordViewModel?>> GetHealthRecordAsync(int? Id)
    {
        try
        {
            if (Id is null || Id <= 0)
                return Result<HealthRecordViewModel?>.Fail("Invalid Id");

            var healthRecord = await _unitOfWork.healthRecordRepository.GetHealthRecordAsync(Id.Value);

            if (healthRecord is null)
                return Result<HealthRecordViewModel?>.NotFound("Health Record Not Found");

            var mappedHealthRecord = new HealthRecordViewModel()
            {
                Height = healthRecord.Height,
                Weight = healthRecord.Weight,
                BloodType = healthRecord.BloodType,
                Note = healthRecord.Note,
            };
            return Result<HealthRecordViewModel?>.OK(mappedHealthRecord);
        }
        catch
        {
            return Result<HealthRecordViewModel?>.Fail("Internal Server Error");
        }
    }

    public async Task<Result<MemberToUpdateViewModel?>> GetMemberToUpdateAsync(int? Id)
    {
        try
        {
            if (Id is null || Id <= 0)
                return Result<MemberToUpdateViewModel?>.Fail("Invalid Id");

            var member = await _unitOfWork.memberRepository.GetByIdAsync(Id.Value);

            if (member is null)
                return Result<MemberToUpdateViewModel?>.NotFound("Member Not Found");

            var model = new MemberToUpdateViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address?.BuildingNumber ?? 0,
                Street = member.Address?.Street ?? "Not Found",
                City = member.Address?.City ?? "Not Found",
                Photo = string.IsNullOrWhiteSpace(member.Photo) ? "default.png" : member.Photo
            };

            return Result<MemberToUpdateViewModel?>.OK(model);
        }
        catch
        {
            return Result<MemberToUpdateViewModel?>.Fail("Internal Server Error");
        }
    }

    public async Task<Result> UpdateMemberAsync(MemberToUpdateViewModel model)
    {
        try
        {
            if (model == null)
                return Result.Fail("Invalid Model");

            if (model.Id <= 0)
                return Result.Fail("Invalid Id");

            var member = await _unitOfWork.memberRepository.GetByIdAsync(model.Id);

            if (member is null)
                return Result.NotFound("Member Not Found");

            member.Email = model.Email;
            member.Phone = model.Phone;

            member.Address ??= new Address(); // Create a new Address if none exists.

            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;

            await _unitOfWork.memberRepository.UpdateAsync(member);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
                return Result.OK();

            return Result.Fail("Failed to update member");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> DeleteMemberAsync(int? Id)
    {
        try
        {
            if (Id is null || Id <= 0)
                return Result.Fail("Invalid Id");

            var member = await _unitOfWork.memberRepository.GetByIdAsync(Id.Value);

            if (member is null)
                return Result.NotFound("Member Not Found");

            await _unitOfWork.memberRepository.DeleteAsync(member);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
                return Result.OK();

            return Result.Fail("Failed to delete member");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }
}
