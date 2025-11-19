using College_System.Models.Authentication.Login;
using College_System.Models.Authentication.SignUp;
using College_System.Models;
using System.Security.Claims;

namespace College_System.Services.Autho
{
    public interface IAuthoService
    {
        Task<(int StatusCode, Response Response)> Register(RegisterUser registerUser, string role);
        Task<(int StatusCode, Response Response)> Login(LoginModel loginModel);
        Task<(int StatusCode, Response Response)> GenerateOTP(ClaimsPrincipal userclaim);
        Task<(int StatusCode, Response Response)> LoginWithOTP(string code, string username);
        Task<(int StatusCode, Response Response)> GetProfile(ClaimsPrincipal user);
        Task<(int StatusCode, Response Response)> ForgetPassword(string email);
        Task<(int StatusCode, Response Response)> ResetPassword(ResetPassword resetPasswordRequest);
    }
}
