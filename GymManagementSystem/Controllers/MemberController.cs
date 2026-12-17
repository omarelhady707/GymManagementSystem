using GymManagementSystem.BLL.DTOS.Member;
using GymManagementSystem.BLL.Services.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]

    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService= memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members =await _memberService.GetMembersDtosAsync(cancellationToken: ct);
            return View(members);
        }
        public async Task<IActionResult> HealthRecordDetails(int id,CancellationToken ct )
        {
            var healthRecord = await _memberService.GetHealthRecordByMemberIdsAsync(id, ct);
            if (healthRecord == null)
            {
                TempData["ErrorMessage"] = "There is no thing about this Member";
                return RedirectToAction("Index");

            }
            return View("HealthRecordView",healthRecord);

        }
        public async Task<IActionResult> MemberDetails(int id,CancellationToken ct)
        {
          var member=  await _memberService.GetMemberByIdsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "There is no thing about this Member";
               return RedirectToAction("Index");
            }
            return View("MemberDetails",member);
        }
        public  IActionResult Create(CancellationToken ct)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberDto member,CancellationToken ct)
        {
           var res = await _memberService.AddMemberDtosAsync(member, ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Member Added SucssessFully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Failed To Create!";

            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult>EditMember(int id,CancellationToken ct)
        {
           var mem= await _memberService.GetMemberToUpdatesAsync(id, ct);
            Console.WriteLine(id);
           if(mem == null)
            {
                return RedirectToAction("Index");
            }
            return View(mem);
        }
        [HttpPost]
        public async Task<IActionResult> EditMember(int id,MemberToUpdateDto member ,CancellationToken ct)
        {
            var updatemember = await _memberService.UpdateMemberAsync(id, member, ct);
            if (!updatemember)
            {
                TempData["ErrorMessage"] = "Member Failed To Updated!";

            }
            else { 
                TempData["SucsessMessage"] = "Member Updated SucssessFully!";
            }
            return  RedirectToAction("Index");
        }
        public IActionResult Delete(int id,CancellationToken ct)
        {
            return View(id);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var res=await _memberService.DeleteMemberAsync(id, ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Member Deleted SucssessFully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Member Failed To Delete!";

            }
            return RedirectToAction("Index");

        }
    }
}
