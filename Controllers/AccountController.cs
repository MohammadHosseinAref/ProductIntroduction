using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductIntroduction.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.Controllers
{
    public class AccountController : Controller
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> roleManager;
        public AccountController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager, RoleManager<IdentityRole> _roleManager)
        {
            signInManager = _signInManager;
            userManager = _userManager;
            roleManager = _roleManager;
        }
        public async Task<IActionResult> Login()
        {
           await AddUser();
            return View();
        }

        private async Task<IActionResult> AddUser()
        {
            try
            {
                if (roleManager.Roles.Select(x => x.Name).Count() == 0)
                {
                    List<string> roles = new List<string>() { "admin", "ManegmentSite","Users"};
                    foreach (var x in roles)
                    {
                        if (await roleManager.FindByNameAsync(x) == null)
                        {
                            IdentityRole role = new IdentityRole(x);
                            await roleManager.CreateAsync(role);
                        }
                    }
                    if (await userManager.FindByNameAsync("mohammad.aref2011@yahoo.com") == null)
                    {
                        ApplicationUser adminuser = new ApplicationUser
                        {
                            UserName = "mohammad.aref2011@yahoo.com",
                            Email = "mohammad.aref2011@yahoo.com",
                            EmailConfirmed = true,
                        };
                        await userManager.CreateAsync(adminuser, "MH&&aref2011MM");
                        await userManager.AddToRoleAsync(adminuser, "admin");
                    }
                }
                ApplicationUser newuser = new ApplicationUser()
                {
                    Email = "AdminisTratore@gmail.com",
                    UserName = "AdminisTratore@gmail.com",
                    PhoneNumber = "09365521452"
                };
                // If the user registers successfully, he will display a message
                var result = await userManager.CreateAsync(newuser, "MH&&aref2011MM");
                var resultRole = await userManager.AddToRoleAsync(newuser, "ManegmentSite");
                if (result.Succeeded)
                {
                    return Ok();
                }
                else
                    return NotFound();
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                throw;
            }
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}