using GymManagmentSystem.Entities;
using MVC04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC03.Repositories.Interfaces
{
    public interface IMemberShipRepository:IGenaricRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip,bool>>?predicate=null,CancellationToken ct=default);
    }
}
