using WebAPI_simple.Models.DTO;
using System.Threading.Tasks;
using System.Collections.Generic; 
namespace WebAPI_simple.Repositories 
{
    public interface IAuthRepository
    {
        Task<bool> Register(RegisterRequestDto registerRequestDto);
        Task<string?> Login(LoginRequestDto loginRequestDto);
        Task<List<string>> GetUserRoles(string username); 
    }
}