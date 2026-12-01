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
    }
}
