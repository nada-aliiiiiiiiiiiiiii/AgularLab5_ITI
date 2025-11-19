using Autho_Email.Models;
using College_System.Models.Authentication.Login;
using College_System.Models.Authentication.SignUp;
using College_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Autho_Email.Services;

namespace College_System.Services.Autho
{
    public class AuthoService : IAuthoService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        public readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        public AuthoService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager,
            IConfiguration configuration, IEmailService emailService, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _emailService = emailService;
            _signInManager = signInManager;
        }


        // Generate Token
        private JwtSecurityToken GetToken(List<Claim> authclaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]));
            var token = new JwtSecurityToken(
                claims: authclaims,
                 issuer: _configuration["Jwt:Issuer"],
                 audience: _configuration["Jwt:Audience"],
                  expires: DateTime.Now.AddHours(3),
                  signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                   );

            return token;
        }


        // 1-Register
        public async Task<(int StatusCode, Response Response)> Register([FromBody] RegisterUser registeruser, string role)
        {
            // 1- check user exist
            var UserExist = await _userManager.FindByEmailAsync(registeruser.Email);
            if (UserExist != null)
            {
                return (StatusCodes.Status403Forbidden,
                    new Response { Status = "Error", Message = "User already exists!" });
            }

            // 2-  create new  user
            IdentityUser user = new()
            {
                Email = registeruser.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = registeruser.Username,
                TwoFactorEnabled = true
            };

            // 3- check & assign user
            if (await _roleManager.RoleExistsAsync(role))
            {
                var result = await _userManager.CreateAsync(user, registeruser.Passsword);

                if (!result.Succeeded)
                {
                    return (StatusCodes.Status500InternalServerError,
                        new Response { Status = "Error", Message = "User Failed to create" });
                }

                await _userManager.AddToRoleAsync(user, role);

                // send verify the email
                var confirmationText = "your account created successfully \n\n Wish you have a good day 🌟";
                var message = new Message(new string[] { user.Email }, "Confirmation Email", confirmationText);
                _emailService.SendEmail(message);

                return (StatusCodes.Status200OK,
                    new Response { Status = "Success", Message = $"User Created & email sent to {user.Email} Successfully" });

            }
            else
            {
                return (StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = "This Role not Exist." });
            }




        }



        // 2- Login
        [HttpPost("Login")]
        public async Task<(int StatusCode, Response Response)> Login([FromBody] LoginModel loginModel)
        {
            // 1- Check the user
            var user = await _userManager.FindByEmailAsync(loginModel.Email);

            // 2-Check the password
            if (user != null && await _userManager.CheckPasswordAsync(user, loginModel.Password))
            {
                // 3- Claimlist creation
                var authoClaims = new List<Claim>
                {
                   new Claim (ClaimTypes.NameIdentifier, user.Id),
                   new Claim (ClaimTypes.Name,user.UserName),
                   new Claim (ClaimTypes.Email,user.Email),
                   new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                // 4- add role to the list 
                var userRoles = await _userManager.GetRolesAsync(user);
                foreach (var role in userRoles)
                {
                    authoClaims.Add(new Claim(ClaimTypes.Role, role));
                }



                // 5- generate the token with claim
                var jwtToken = GetToken(authoClaims);

                // 6- return the token
                return (StatusCodes.Status200OK, new Response
                {
                    Status = "Success",
                    Message = "Login successful",
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                    Expiration = jwtToken.ValidTo
                });

            }

            return (StatusCodes.Status401Unauthorized,
                        new Response { Status = "Error", Message = "Unauthorized" });
        }

        // 3-Generate OTP
        [HttpGet("Generate_OTP")]
        [Authorize]
        public async Task<(int StatusCode, Response Response)> GenerateOTP(ClaimsPrincipal userclaim)
        {
            var userIdClaim = userclaim.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var usernameClaim = userclaim.FindFirst(ClaimTypes.Name)?.Value;
            var user = await _userManager.FindByNameAsync(usernameClaim);

            // Check if the user exists and two-factor authentication is enabled
            if (user == null)
            {
                return (StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = "User not found." });
            }

            if (user.TwoFactorEnabled)
            {

                var token = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");
                var message = new Message(new string[] { user.Email }, "OTP Confirmation", token);
                _emailService.SendEmail(message);

                return(StatusCodes.Status200OK, new Response { Status = "Success", Message = $"We have sent an OTP to your Email {user.Email}" });
            }

            return (StatusCodes.Status500InternalServerError,
                new Response { Status = "Error", Message = "Two-factor authentication is not enabled for this user." });
        }


        // 4- Login with OTP
        [HttpPost("login-2FA")]
        public async Task<(int StatusCode, Response Response)> LoginWithOTP(string code, string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return (StatusCodes.Status404NotFound,
                    new Response { Status = "Error", Message = $"User not found." });
            }

            // Verify OTP code
            var tokenVerified = await _userManager.VerifyTwoFactorTokenAsync(user, "Email", code);
            if (tokenVerified)
            {
                var authClaims = new List<Claim>
                {
                   new Claim (ClaimTypes.NameIdentifier, user.Id),
                   new Claim (ClaimTypes.Name,user.UserName),
                   new Claim (ClaimTypes.Email,user.Email),
                   new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };
                var userRoles = await _userManager.GetRolesAsync(user);
                foreach (var role in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, role));
                }

                var jwtToken = GetToken(authClaims);

                return (StatusCodes.Status200OK, new Response
                {
                    Status = "Success",
                    Message = "Login successful",
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                    Expiration = jwtToken.ValidTo
                });
            }

            return (StatusCodes.Status404NotFound,
                new Response { Status = "Error", Message = $"Invalid Code or User Not Found" });
        }


        // 5- Get Profile
        [HttpGet("profile")]
        [Authorize]
        public async Task<(int StatusCode, Response Response)> GetProfile(ClaimsPrincipal user)
        {
            // Retrieve user claims
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var usernameClaim = user.FindFirst(ClaimTypes.Name)?.Value;
            var emailClaim = user.FindFirst(ClaimTypes.Email)?.Value;


            var profile = new
            {
                Username = usernameClaim,
                Email = emailClaim
            };

            return (StatusCodes.Status200OK, new Response { Status = "Success", Message = "Profile retrieved successfully", Data = profile });
        }


        //6- Forget password 
        [HttpPost("ForgetPassword")]
        [AllowAnonymous]
        public async Task<(int StatusCode, Response Response)> ForgetPassword([Required] string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var message = new Message(new string[] { user.Email }, "Password Reset Token", token);
                _emailService.SendEmail(message);
                return (StatusCodes.Status200OK,
                    new Response { Status = "Success", Message = $"Password reset token has been sent to {user.Email}." });
            }
            return (StatusCodes.Status400BadRequest,
                   new Response { Status = "Error", Message = $"Could not send reset token to email. Please try again." });
        }

        // 7- Reset Password
        [HttpPost("ResetPassword")]
        [AllowAnonymous]
        public async Task<(int StatusCode, Response Response)> ResetPassword(ResetPassword resetPasswordRequest)
        {
            var user = await _userManager.FindByEmailAsync(resetPasswordRequest.Email);

            if (user != null)
            {
                var resetPasswordResult = await _userManager.ResetPasswordAsync(user, resetPasswordRequest.Token, resetPasswordRequest.ConfirmPassword);
                if (resetPasswordResult.Succeeded)
                {
                    return (StatusCodes.Status200OK,
                        new Response { Status = "Success", Message = $"Password has been changed successfully." });
                }

                return (StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = $"Could not reset password. Please check your email or try again." });
            }
            return (StatusCodes.Status400BadRequest,
                   new Response { Status = "Error", Message = $"Could not reset password. Please check your email or try again." });
        }
    }
}
