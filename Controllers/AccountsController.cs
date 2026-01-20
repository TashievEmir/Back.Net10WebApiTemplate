using BackTemplate.Net10.Authorization;
using BackTemplate.Net10.Interfaces;
using BackTemplate.Net10.Models.Accounts;
using BackTemplate.Net10.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BackTemplate.Net10.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]/[action]")]
    public class AccountsController : BaseController
    {
        private readonly IAccountService _accountService;
        private readonly FileService _fileService;
        private readonly TokenService _tokenService;
        private readonly PasswordService _passwordService;

        public AccountsController(
            IAccountService accountService, 
            FileService fileService
            )
        {
            _accountService = accountService;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<string> Migrate()
        {
            var result = await _accountService.Migrate();
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<AuthenticateResponse>> Authenticate(AuthenticateRequest model)
        {
            var response = await _accountService.Authenticate(model, ipAddress());
            setTokenCookie(response.RefreshToken);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult<AuthenticateResponse> RefreshToken([Required] string token)
        {
            var refreshToken = token;
            var response = _tokenService.RefreshToken(refreshToken, ipAddress());
            setTokenCookie(response.RefreshToken);
            return Ok(response);
        }

        [HttpPost]
        public IActionResult RevokeToken(RevokeTokenRequest model)
        {
            // accept token from request body or cookie
            var token = model.Token ?? Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(token))
                return BadRequest(new { message = "Token is required" });

            // users can revoke their own tokens and admins can revoke any tokens
            if (!Account.OwnsToken(token))
                return Unauthorized(new { message = "Unauthorized" });

            _tokenService.RevokeToken(token, ipAddress());
            return Ok(new { message = "Token revoked" });
        }

        //[AllowAnonymous]
        //[HttpPost("register")]
        //public IActionResult Register(RegisterRequest model)
        //{
        //    _accountService.Register(model, Request.Headers["origin"]);
        //    return Ok(new { message = "Registration successful, please check your email for verification instructions" });
        //}

        //[AllowAnonymous]
        //[HttpPost("verify-email")]
        //public IActionResult VerifyEmail(VerifyEmailRequest model)
        //{
        //    _accountService.VerifyEmail(model.Token);
        //    return Ok(new { message = "Verification successful, you can now login" });
        //}

        //[AllowAnonymous]
        //[HttpPost("forgot-password")]
        //public IActionResult ForgotPassword(ForgotPasswordRequest model)
        //{
        //    _accountService.ForgotPassword(model, Request.Headers["origin"]);
        //    return Ok(new { message = "Please check your email for password reset instructions" });
        //}

        //[AllowAnonymous]
        //[HttpPost("validate-reset-token")]
        //public IActionResult ValidateResetToken(ValidateResetTokenRequest model)
        //{
        //    _accountService.ValidateResetToken(model);
        //    return Ok(new { message = "Token is valid" });
        //}

        //[AllowAnonymous]
        //[HttpPost("reset-password")]
        //public IActionResult ResetPassword(ResetPasswordRequest model)
        //{
        //    _accountService.ResetPassword(model);
        //    return Ok(new { message = "Password reset successful, you can now login" });
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountResponse>>> GetAll()
        {
            var accounts = await _accountService.GetAll();
            return Ok(accounts);
        }

        [HttpGet("{id:int}")]
        public ActionResult<AccountResponse> GetById(int id)
        {
            // users can get their own account and admins can get any account
            if (id != Account.Id)
                return Unauthorized(new { message = "Unauthorized" });

            var account = _accountService.GetById(id);
            return Ok(account);
        }
        [HttpGet]
        public IActionResult ToggleActivation(long id)
        {
            var message = _accountService.ToggleActivation(id);
            return Ok(message);
        }

        [HttpPost]
        public ActionResult<AccountResponse> Create(CreateAccountRequest model)
        {
            var account = _accountService.Create(model);
            return Ok(account);
        }

        [HttpPut]
        public ActionResult<AccountResponse> Update(long gid, UpdateAccountRequest model)
        {
            // users can update their own account and admins can update any account
            if (gid != Account.Id)
                return Unauthorized(new { message = "Unauthorized" });

            var account = _accountService.Update(gid, model);
            return Ok(account);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            // users can delete their own account and admins can delete any account
            if (id != Account.Id)
                return Unauthorized(new { message = "Unauthorized" });

            _accountService.Delete(id);
            return Ok(new { message = "Account deleted successfully" });
        }

        // helper methods

        private void setTokenCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            Response.Cookies.Append("refreshToken", token, cookieOptions);
        }

        private string ipAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"];
            else
                return HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
        }
    }
}
