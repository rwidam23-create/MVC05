using GymManagmentSystem.Entities;
using System.Collections;
using System.Linq.Expressions;

namespace MVC04.Repositories.Interfaces
{
    public interface IMemberRepository:IGenaricRepository<Member>
    {
        Task<Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int MemberId, DateTime now, CancellationToken ct = default);
    }
}
