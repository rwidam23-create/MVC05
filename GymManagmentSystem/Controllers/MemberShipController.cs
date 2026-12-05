using Microsoft.AspNetCore.Mvc;
using MVC04.Services.Interfaces;

namespace MVC04.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var membership=await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(membership);
        }
    }
}
