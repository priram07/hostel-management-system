using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace HostelWeb.Filters
{
    public class CustomAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public CustomAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            // Not logged in (no valid login cookie) -> go to the login page
            if (user.Identity == null || !user.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // Session expired but the login cookie is still valid -> fill the session again
            var session = context.HttpContext.Session;
            if (string.IsNullOrEmpty(session.GetString("UserRole")))
            {
                session.SetString("UserName", user.Identity.Name ?? string.Empty);
                session.SetString("UserRole", user.FindFirstValue(ClaimTypes.Role) ?? string.Empty);

                if (int.TryParse(user.FindFirstValue("StudentId"), out int studentId))
                    session.SetInt32("StudentId", studentId);
            }

            // Logged in but the role is not allowed -> access denied page
            if (_roles.Length > 0 && !_roles.Any(role => user.IsInRole(role)))
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                return;
            }
        }
    }
}
