using AutoMapper;
using GymManagementSystem.BLL.Services.MemberShips.Interfaces;
using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.BLL.Common;
namespace GymManagementSystem.BLL.Services.MemberShips.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public MemberShipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IEnumerable<MemberShipViewModel>>> GetAllMembershipAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var memberShips = await _unitOfWork.memberShipRepository.GetAllMemberShipsWithMembersAndPlansAsync(null, cancellationToken);
                var mapped = _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);                
                    return Result<IEnumerable<MemberShipViewModel>>.OK(mapped);
            }
            catch
            {
                return Result<IEnumerable<MemberShipViewModel>>.Fail("Internal Server error");
            }
        }

        public async Task<Result<IEnumerable<MemberSelectViewModel>>> GetMembersForSelectAsync()
        {
            try
            {
                var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
                var mapped = _mapper.Map<IEnumerable<MemberSelectViewModel>>(members);

                return Result<IEnumerable<MemberSelectViewModel>>.OK(mapped);
            }
            catch
            {
                return Result<IEnumerable<MemberSelectViewModel>>.Fail("Internal server error");
            }
        }

        public async Task<Result<IEnumerable<PlanSelectViewModel>>> GetPlansForSelectAsync()
        {
            try
            {
                var plans = await _unitOfWork.planRepository.GetActivePlansAsync();
                var mapped = _mapper.Map<IEnumerable<PlanSelectViewModel>>(plans);
                return Result<IEnumerable<PlanSelectViewModel>>.OK(mapped);
            }
            catch
            {
                return Result<IEnumerable<PlanSelectViewModel>>.Fail("Internal server error");
            }
        }
        public async Task<Result> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken cancellationToken = default)
        {
            try
            {
                var isMemberExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Id == model.MemberId, cancellationToken);
                if (!isMemberExists)
                    return Result.NotFound("Member Not Found");

                var plan = await _unitOfWork.planRepository.GetByIdAsync(model.PlanId);

                if (plan is null)
                    return Result.NotFound("Plan Not Found");

                if (!plan.IsActive)
                    return Result.Fail("Plan Is Not Active");
                var hasActiveMembership = await _unitOfWork.memberShipRepository.AnyAsync(m => m.MemberId == model.MemberId
                                                                                           && m.EndDate > DateTime.Now
                                                                                           && m.CreatedAt <= DateTime.Now,
                                                                                           cancellationToken);
                if (hasActiveMembership)
                    return Result.Validation("Member Already Has An Active Membership");

                var entity = _mapper.Map<MemberShip>(model);

                entity.EndDate = entity.CreatedAt.AddDays(plan.DurationDays);

                await _unitOfWork.memberShipRepository.AddAsync(entity);

                var result = await _unitOfWork.SaveChangesAsync();

                if (result > 0)
                {
                    return Result.OK();
                }

                return Result.Fail("Membership Was Not Created");
            }
            catch
            {
                return Result.Fail("Internal server error");
            }
        }
        public async Task<Result> CancelMemberShipAsync(int memberId, CancellationToken cancellationToken = default)
        {
            try
            {
                var memberShip = await _unitOfWork.memberShipRepository.GetActiveMemberShipByMemberIdAsync(memberId, cancellationToken);
                if (memberShip == null)
                    return Result.NotFound("Active Membership Not Found");

                await _unitOfWork.memberShipRepository.DeleteAsync(memberShip);
                var result = await _unitOfWork.SaveChangesAsync() > 0;
                if (result)
                    return Result.OK();
                return Result.Fail("Failed To delete MemberShip");
            }
            catch
            {
                return Result.Fail("Internal Server error");
            }
        }

    }
}
