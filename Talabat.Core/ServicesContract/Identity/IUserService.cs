using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.DTOs.Identity;

namespace Talabat.Core.ServicesContract.Identity
{
    public interface IUserService
    {
        Task<UserDto> LogInAsync(LogInDto logInDTO);
        Task<UserDto> Registeration(RegisterationDto registerationDTO);
        //Task<bool> CheckEmailExist(string email);
        Task<UserDto> GetCurrentUserAsync(string email);
    }
}
