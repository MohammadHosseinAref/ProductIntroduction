using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ProductIntroduction.Models;

using System.Net;
using ProductIntroduction.Extensions.ViewModels;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/AccountApi")]
    public class AccountApiController : ControllerBase
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> roleManager;
        public AccountApiController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager, RoleManager<IdentityRole> _roleManager)
        {
            signInManager = _signInManager;
            userManager = _userManager;
            roleManager = _roleManager;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<JsonResult> Login([FromBody]ApplicationUserViewModel moode)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(moode.Email_username);
                if (user != null)
                {
                    if (await userManager.IsEmailConfirmedAsync(user) == false)
                    {
                        return new JsonResult(new { status = (int)HttpStatusCode.NotFound, message = "متاسفانه ایمیل شما تایید نشد " });
                    }//"MH&&aref2011MM"
                    var result = await signInManager.PasswordSignInAsync(moode.Email_username,moode.Pass , false, false);
                    if (result.Succeeded)
                    {
                        //if (user.UserName == "admin@gmail.com")
                        //    return RedirectToAction("Index", "AdminManeger");
                        var RoleUser = await userManager.GetRolesAsync(user);
                        return new JsonResult(new { status = (int)HttpStatusCode.OK, message = true });
                    }
                else
                {
                    return new JsonResult(new { status = (int)HttpStatusCode.NotFound, message = "خطا" });

                }
                }
                return new JsonResult(new { status = (int)HttpStatusCode.NotFound, message = "شما در سایت ثبت نام نشده اید" });
            }
            catch (Exception EX)
            {
                return new JsonResult(new { status = (int)HttpStatusCode.ExpectationFailed, message = EX.Message });
            }

        }
        [Route("Register")]
        [HttpPost]
        public async Task<IActionResult> Register([FromBody]ApplicationUserViewModel user)
        {
            try
            {
                ApplicationUser newuser = new ApplicationUser()
                {
                    Email = user.Email_username,
                    UserName = user.Email_username,
                    EmailConfirmed=true,
                    PhoneNumber = user.Phone
                };

                // If the user registers successfully, he will display a message
                var result = await userManager.CreateAsync(newuser, user.Pass);
                var resultRole = await userManager.AddToRoleAsync(newuser, "Users");
                if (result.Succeeded)
                {
                    return Ok(new { status = (int)System.Net.HttpStatusCode.OK, message = "ثبت نام شدین" });
                }
                else if (result.ToString() == "Failed : DuplicateUserName")
                    return NotFound(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = "ثبت نام انجام نشد. ایمیل شما تکراریست شما قبل عضو شده اید " });
                else
                    return NotFound(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = "خطا در ثبت نام ، ثبت نام انجام نشد" });
            }
            catch (Exception ex)
            {
                return NotFound(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }

        }
        [Route("Logout")]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "home");
        }
    }
}