using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IMemberRepository memberRepository { get;  }
        public IHealthRecordRepository healthRecordRepository { get;  }
        public IPlanRepository planRepository { get; } 
        public ISessionRepository sessionRepository { get; }
        IMemberShipRepository memberShipRepository { get; }
        IBookingRepository bookingRepository { get; }
        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity,new();

      public Task<int> SaveChangesAsync();
    }
}
