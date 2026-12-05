using Microsoft.AspNetCore.Mvc;
using MVC04.Repositories.Classes;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.Members;

namespace MVC04.Controllers
{
    public class MemberController : Controller
    {
        public readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService= memberService;
        }
        public  async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var members= await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct=default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Members not found";

                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct) 
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Could not create member. Check age (16+), email and phone.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Edit(int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            { 
                return View(model);
            }
            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "No changes were Saved");
                return View(model);
            }
            
                TempData["SuccessMessage"] = "Member created successfully.";

                return RedirectToAction(nameof(Index));
            
        }
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)

                TempData["SuccessMessage"] = "Member Deleted Successfully";

            else

                TempData["ErrorMessage"] = "Member can not be deleted";
            return RedirectToAction(nameof(Index));
        }
    }
    
}
