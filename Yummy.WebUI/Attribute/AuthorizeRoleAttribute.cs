using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;


namespace Yummy.WebUI.Attribute
{
	public class AuthorizeRoleAttribute : IAuthorizationFilter
	{
		private readonly string _role;

		public AuthorizeRoleAttribute(string role)
		{
			_role = role;
		}

		public void OnAuthorization(AuthorizationFilterContext context)
		{
			var token = context.HttpContext.Request.Cookies["jwtToken"];

			if (string.IsNullOrEmpty(token))
			{
				context.Result = new RedirectToActionResult("Login", "Admin", null);
				return;
			}

			var handler = new JwtSecurityTokenHandler();
			var jwt = handler.ReadJwtToken(token);

			var userRole = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

			if (userRole != _role)
			{
				context.Result = new ForbidResult();
				return;
			}
		}
	}
}
