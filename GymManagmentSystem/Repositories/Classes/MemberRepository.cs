using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using MVC04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC04.Repositories.Classes
{
   
    public class MemberRepository :GenaricRepository<Member> ,IMemberRepository
    {
        
        private readonly GymDBContext _dbContext;
        public MemberRepository(GymDBContext dBContext):base(dBContext)
        {
            
            _dbContext= dBContext;
        }

     

        public async Task<Member> GetMemberWithCurrentOrUpcomingMembershipAsync(int MemberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberShips.Where(mp => mp.EndDate > DateTime.Now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == MemberId,ct);
            
        }

       
        
    }
}
