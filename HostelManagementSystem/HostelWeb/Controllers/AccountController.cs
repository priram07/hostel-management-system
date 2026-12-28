using HostelWeb.DTOs;
using HostelWeb.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HostelWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _api;
        private readonly CaptchaService _captcha;

        public AccountController(ApiService api, CaptchaService captcha)
        {
            this._api = api;
            this._captcha = captcha;
        }

        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View(new LoginDTO());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var token = Request.Form["g-recaptcha-response"].ToString();
                if (!_captcha.Verify(token))
                {
                    ModelState.AddModelError("", "Please tick the \"I'm not a robot\" box");
                    return View(model);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not reach Google reCAPTCHA. Check your internet connection.");
                return View(model);
            }

            ApiResult result;
            try
            {
                result = _api.Post("Auth/login", new { model.Username, model.Password });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not connect to the API. Check that HostelAPI is running.");
                return View(model);
            }

            UserReadDTO? user = result.Success ? result.As<UserReadDTO>() : null;
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View(model);
            }

            // Claims: who the user is and which role they have
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };
            if (user.StudentId.HasValue)
                claims.Add(new Claim("StudentId", user.StudentId.Value.ToString()));

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            // Cookie: "Remember me" keeps the login for 14 days, otherwise 30 minutes
            var properties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.Add(model.RememberMe ? TimeSpan.FromDays(14) : TimeSpan.FromMinutes(30))
            };
            await HttpContext.SignInAsync("MyCookieAuth", principal, properties);

            // Session: keep the user info for quick access
            HttpContext.Session.Clear();
            HttpContext.Session.SetString("UserName", user.Username);
            HttpContext.Session.SetString("UserRole", user.Role);
            if (user.StudentId.HasValue)
                HttpContext.Session.SetInt32("StudentId", user.StudentId.Value);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
