using DTOs;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface ILoginService
    {
        Task<UserSessionDto?> LoginAsync(LoginDto loginDto);
    }
}