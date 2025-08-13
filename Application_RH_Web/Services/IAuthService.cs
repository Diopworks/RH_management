using Application_RH_Web.Dtos;

namespace Application_RH_Web.Services
{

     public interface IAuthService
    {
        Task<string> Register(RegisterDto dto);
        Task<string> Login(LoginDto dto);
    }
}
