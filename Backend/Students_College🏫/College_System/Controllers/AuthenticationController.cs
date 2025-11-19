using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Autho_Email.Services;
using College_System.Models;
using College_System.Models.Authentication.Login;
using College_System.Models.Authentication.SignUp;
using College_System.Services;
using College_System.Services.Autho;
using System.ComponentModel.DataAnnotations;

namespace College_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthoController : ControllerBase
    {
        private readonly IAuthoService _authoService;

        public AuthoController(IAuthoService authoService)
        {
            _authoService = authoService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterUser registerUser, string role)
        {
            var result = await _authoService.Register(registerUser, role);
            return StatusCode(result.StatusCode, result.Response);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            var result = await _authoService.Login(loginModel);
            return StatusCode(result.StatusCode, result.Response);
        }

        [HttpGet("Generate_OTP")]
        [Authorize]
        public async Task<IActionResult> GenerateOTP()
        {
            var result = await _authoService.GenerateOTP(User);
            return StatusCode(result.StatusCode, result.Response);
        }

        [HttpPost("login-2FA")]
        public async Task<IActionResult> LoginWithOTP(string code, string username)
        {
            var result = await _authoService.LoginWithOTP(code, username);
            return StatusCode(result.StatusCode, result.Response);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var result = await _authoService.GetProfile(User);
            return StatusCode(result.StatusCode, result.Response);
        }

        [HttpPost("ForgetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword([Required] string email)
        {
            var result = await _authoService.ForgetPassword(email);
            return StatusCode(result.StatusCode, result.Response);
        }

        [HttpPost("ResetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPassword resetPasswordRequest)
        {
            var result = await _authoService.ResetPassword(resetPasswordRequest);
            return StatusCode(result.StatusCode, result.Response);
        }
    }
}
