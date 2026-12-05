using AutoMapper;
using MVC03.Repositories.Interfaces;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.MemberShip;

namespace MVC04.Services.Classes
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShipRepository memberShipRepository,IMapper mapper)
        {

            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct)
        {
            var memberships = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }
    }
}
