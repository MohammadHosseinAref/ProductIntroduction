//using System;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Linq;
//using System.Net.Http;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;
//using GYM.Models;
//using GYM.Services.ViewModels;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;

//namespace GYM.APIControllers
//{
//    [Produces("application/json")]
//    [Route("Account")]
//    public class APIAccountController : ControllerBase
//    {
//        UserManager<ApplicationUser> userManager;
//        SignInManager<ApplicationUser> signInManager;
//        RoleManager<IdentityRole> roleManager;
//        public APIAccountController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager, RoleManager<IdentityRole> _roleManager)
//        {
//            signInManager = _signInManager;
//            userManager = _userManager;
//            roleManager = _roleManager;
//        }
//        #region ثبت نام
//        [Route("RegisterUser")]
//        [HttpPost]
//        public async Task<IActionResult> Register([FromBody]ApplicationUserVM user)
//        {
//            if (roleManager.Roles.Select(x => x.Name).Count() == 0)
//            {
//                List<string> roles = new List<string>() { "admin", "Gym", "Teacher", "Student" };
//                foreach (var x in roles)
//                {
//                    if (await roleManager.FindByNameAsync(x) == null)
//                    {
//                        IdentityRole role = new IdentityRole(x);
//                        await roleManager.CreateAsync(role);
//                    }
//                }
//                if (await userManager.FindByNameAsync("admin@gmail.com") == null)
//                {
//                    ApplicationUser adminuser = new ApplicationUser
//                    {
//                        UserName = "admin@gmail.com",
//                        Email = "admin@gmail.com",
//                        EmailConfirmed = true,
//                        FirstName = "مدیر سایت"
//                    };
//                    await userManager.CreateAsync(adminuser, "pP=-0987");
//                    await userManager.AddToRoleAsync(adminuser, "admin");
//                }
//            }
//            ApplicationUser newuser = new ApplicationUser()
//            {
//                FirstName = user.NameFamily,
//                Email = user.EmailUser,
//                UserName = user.EmailUser,
//                PhoneNumber = user.Phone
//            };
//            // If the user registers successfully, he will display a message
//            var result = await userManager.CreateAsync(newuser, user.Pass);
//            var resultRole = await userManager.AddToRoleAsync(newuser, user.RoleName);
//            if (result.Succeeded)
//            {
//                return Ok("ثبت نام شدین");
//            }
//            else if (result.ToString() == "Failed : DuplicateUserName")
//                return NotFound("ثبت نام انجام نشد. ایمیل شما تکراریست شما قبل عضو شده اید ");
//            else
//                return NotFound("خطا در ثبت نام ، ثبت نام انجام نشد");
//        }
//        #endregion
//        #region ورود
//        [HttpPost]
//        [Route("LoginUser")]
//        public async Task<IActionResult> Login([FromBody]ApplicationUserVM moode)
//        {
//            //var users = await userManager.FindByEmailAsync("vbnm");
//            //var userRole= await userManager.GetRolesAsync(users);
//            var user = await userManager.FindByEmailAsync(moode.EmailUser);
//            if (user != null)
//            {
//                if (await userManager.IsEmailConfirmedAsync(user) == false)
//                {
//                    return NotFound(new { ErrorMessageLogin = "متاسفانه ایمیل شما تایید نشد " });
//                }
//                var result = await signInManager.PasswordSignInAsync(moode.EmailUser, moode.Pass, false, true);
//                if (result.Succeeded)
//                {
//                    //if (user.UserName == "admin@gmail.com")
//                    //    return RedirectToAction("Index", "AdminManeger");
//                    var claims = new[]
//{
//                    new Claim(JwtRegisteredClaimNames.Sub,user.UserName),
//                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//                };
//                    var signinkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("this is my custom Secret key for authnetication"));
//                    var token = new JwtSecurityToken(
//                    issuer: "http://oec.com",
//                    audience: "http://oec.com",
//                    expires: DateTime.UtcNow.AddMonths(5),
//                    claims: claims,
//                    signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(signinkey, SecurityAlgorithms.HmacSha256));
//                    var RoleUser = await userManager.GetRolesAsync(user);
//                    return Ok(new
//                    {
//                        RoleUser = RoleUser,
//                        FirstName = user.FirstName,
//                        Username = user.UserName,
//                        tolek = new JwtSecurityTokenHandler().WriteToken(token),
//                        Exception = token.ValidTo
//                    });
//                }
//                else
//                {
//                    return NotFound(new { ErrorMessageLogin = "نام کاربری یا رمز عبور اشتباه است" });
//                }
//            }
//            else
//                return NotFound(new { ErrorMessageLogin = "شما در سایت ثبت نام نشده اید" });
//        }
//        #endregion
//        [Authorize]
//        [HttpGet]
//        public async Task<IActionResult> test()
//        {


//            return Ok("okkkkk");
//        }

//    }
//}