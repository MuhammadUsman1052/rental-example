using Microsoft.EntityFrameworkCore;
using RentalSystem.Base;
using RentalSystem.DTOS;
using RentalSystem.Models;
using static RentalSystem.Base.Enums;

namespace RentalSystem.Services
{
    public class UserService : ResponseHandler, IUserService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly EmailService _emailService;
        public UserService(AppDbContext context, IWebHostEnvironment webHostEnvironment, EmailService emailService)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
        }

        public async Task<Base.Response<string>> SignUp(UserDto model)
        {
            try
            {
                if (!Enum.TryParse<UserRole>(model.userRole, true, out var userRole))
                {
                    return new Base.Response<string>
                    {
                        Message = "Invalid user role",
                        Succeeded = false
                    };
                }
                var existingUser = await _context.Users.AnyAsync(u => u.Email == model.Email);
                if (existingUser)
                {
                    return BadRequest<string>(ResponseMeassages.AlreadyExists);
                }
                var user = new User
                {
                    Email = model.Email,
                    Password = await GenerateHashPassword(model.Password),
                    CreatedBy = model.CreatedBy,
                    PhoneNumber = model.PhoneNumber,
                    UserPic = await Helper.UploadImages(model.UserPic, "UserPics", _webHostEnvironment),
                    userRole = userRole,
                    CreatedDate = DateTime.Now,

                };
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                var userVerification = new UserVerification
                {
                    UserId = user.UserId,
                    Otp = await GenerateRandomOTP(),
                    OtpExpiryTime = DateTime.Now.AddMinutes(5),
                };
                await _context.UserVerifications.AddAsync(userVerification);
                await _context.SaveChangesAsync();
                await _emailService.SendEmailAsync(user.Email, userVerification.Otp);
                return Success<string>(ResponseMeassages.RegisteredSuccessfully);
            }
            catch (Exception)
            {
                return BadRequest<String>(ResponseMeassages.SomethingWentWrong);
            }
        }
        private async Task<string> GenerateHashPassword(string pwd)
        {
            return await Task.FromResult(BCrypt.Net.BCrypt.HashPassword(pwd));
        }
        private async Task<int> GenerateRandomOTP()
        {
            int otp = await Task.Run(() =>
            {
                Random random = new Random();
                return random.Next(100000, 999999);
            });
            return otp;
        }
    }
}
