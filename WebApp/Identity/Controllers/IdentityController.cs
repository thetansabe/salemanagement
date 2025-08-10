using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Identity
{
    public class LoginInfo
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    [ApiController]
    [Route("Identity")]
    public class IdentityController: Controller
    {
        [HttpPost("Login")]
        public async Task<IActionResult> SignIn([FromBody] LoginInfo info)
        {
            var userName = "admin";
            var passWord = "123456";

            if(info.Username != userName ||  info.Password != passWord)
            {
                return new OkObjectResult(new { success = false, message = "Failed! Wrong credentials" });
            }

            // handle login logic
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                new Claim("role", "E00T MANAGER"),
                new Claim("role", "ALL")
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                // Optional - you can add additional properties to the cookie here
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
            return new OkObjectResult(new { success = true, message = "Success! Login succesfully" });
        }

    }
}
