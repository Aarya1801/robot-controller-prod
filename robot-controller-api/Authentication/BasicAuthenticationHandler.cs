using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace robot_controller_api.Authentication
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly Persistence.UserDataAccess _userDataAccess;
        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            Persistence.UserDataAccess userDataAccess)
            : base(options, logger, encoder, clock)
        {
            _userDataAccess = userDataAccess;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            Response.Headers.Add("WWW-Authenticate", "Basic realm=\"Access to the robot controller.\"");
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Basic "))
            {
                Response.StatusCode = 401;
                return Task.FromResult(AuthenticateResult.Fail("Missing or invalid Authorization header."));
            }
            try
            {
                var encoded = authHeader.Substring("Basic ".Length).Trim();
                var credentialBytes = System.Convert.FromBase64String(encoded);
                var credentials = System.Text.Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
                if (credentials.Length != 2)
                {
                    Response.StatusCode = 401;
                    return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header format."));
                }
                var email = credentials[0];
                var password = credentials[1];
                var user = _userDataAccess.GetByEmail(email);
                if (user == null)
                {
                    Response.StatusCode = 401;
                    return Task.FromResult(AuthenticateResult.Fail("Authentication failed."));
                }
                var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<robot_controller_api.Models.UserModel>();
                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
                if (result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
                {
                    Response.StatusCode = 401;
                    return Task.FromResult(AuthenticateResult.Fail("Authentication failed."));
                }
                var claims = new[]
                {
                    new System.Security.Claims.Claim("name", $"{user.FirstName} {user.LastName}"),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role ?? "User"),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email)
                };
                var identity = new System.Security.Claims.ClaimsIdentity(claims, Scheme.Name);
                var principal = new System.Security.Claims.ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
            catch
            {
                Response.StatusCode = 401;
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header encoding."));
            }
        }
    }
}
