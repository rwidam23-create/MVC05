using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using MVC03.Repositories.Interfaces;
using MVC04.Repositories.Classes;
using System.Linq.Expressions;

namespace MVC03.Repositories.Classes
{
    public class MemberShipRepository :GenaricRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDBContext _dBContext;

        public MemberShipRepository(GymDBContext dBContext):base(dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task<List<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dBContext.MemberShips.AsNoTracking().Include(m => m.Plan).Include(m => m.Member);
            if(predicate != null) { query = query.Where(predicate); }
            return await query.OrderBy(m=>m.StartDate).ToListAsync();
        }
    }
}
