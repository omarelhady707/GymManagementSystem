using GymManagementSystem.BLL.DTOS.Account;
using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signinmanger;
        private readonly ILogger<ApplicationUser> _logger;
        public UserManager<ApplicationUser> _user { get; }


        public AccountController(UserManager<ApplicationUser>user,SignInManager<ApplicationUser> signinmanger,ILogger<ApplicationUser>logger)
        {
            _user = user;
            _signinmanger = signinmanger;
            _logger = logger;
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout() {
            await _signinmanger.SignOutAsync();
            return RedirectToAction("Login");
            
        }

        public async Task<IActionResult> Login(CancellationToken ct)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(AccountDto userlogin,CancellationToken ct)
        {
            try
            {
                var user = await _user.FindByEmailAsync(userlogin.Email);
                if (user == null)
                {
                    _logger.LogError("User not Found");
                    ModelState.AddModelError("ValidationErorr", "User Not Found");
                    return View(userlogin);
                }
                var res = await _signinmanger.PasswordSignInAsync(user, userlogin.Password, userlogin.RememberMe, true);
                if (!res.Succeeded)
                {
                    _logger.LogWarning("User Password is un Correct");
                    ModelState.AddModelError("ValidationErorr", "Password or Email is not Correct");
                    return View(userlogin);
                }
                if (res.IsLockedOut)
                {
                    _logger.LogWarning("User is Lockedout , Try Again Later ");
                    ModelState.AddModelError("ValidationErorr", "User is Lockedout , Try Again Later");
                    return View(userlogin);

                }
                else if (res.IsNotAllowed)
                {
                    _logger.LogWarning("User is Not Allowed ");
                    ModelState.AddModelError("ValidationErorr", "User is Not Allowed");
                    return View(userlogin);
                }
                
                await _signinmanger.SignInAsync(user, userlogin.RememberMe);
                _logger.LogInformation("Succsess Login");
                return RedirectToAction("Index", "Home");

            }
            catch (Exception ex) { 
            _logger.LogError($"Error {ex.Message}", ex);
                return View(userlogin);
            }


        }

    }
}
