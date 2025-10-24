using RentalSystem.Base;
using RentalSystem.DTOS;

namespace RentalSystem.Services
{
    public interface IUserService
    {
        Task<Response<string>> SignUp(UserDto model);
        Task<Response<string>> ConfirmEmail(string email, long Otp);
        Task<Response<string>> sendVerificationOTP(string email);
    }
}
