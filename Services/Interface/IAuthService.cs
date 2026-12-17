using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Models.DTOs.AuthDto;
using FluentResults;

namespace Qlabs.Services.Interface
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginDTO loginDTO, string systemIp = "");
        Task<Result<ChangePasswordDto>> ChangePassordAsync(ChangePasswordDto changePasswordDto, int userBioId, bool isVerifyExistingPassword);
    }
}