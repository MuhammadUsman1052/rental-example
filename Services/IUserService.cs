using RentalSystem.DTOS;

namespace RentalSystem.Services
{
    public interface IUserService
    {
        Task<Base.Response<string>> SignUp(UserDto model);
    }
}
