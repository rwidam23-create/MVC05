using MVC04.ViewModel.MemberShip;

namespace MVC04.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct=default);
    }
}
