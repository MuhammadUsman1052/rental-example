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

        public async Task<Response<string>> ConfirmEmail(string email, long Otp)
        {
            try
            {
                var isUserExist = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (isUserExist == null)
                {
                    return BadRequest<string>(ResponseMeassages.NotFound);
                }
                var userVerificaion = await _context.UserVerifications.Where(d => d.UserId == isUserExist.UserId && d.Otp == Otp).FirstOrDefaultAsync();
                if (userVerificaion == null)
                {
                    return BadRequest<string>(ResponseMeassages.InvalidOTP);
                }
                if (userVerificaion.OtpExpiryTime >= DateTime.Now)
                {
                    isUserExist.isVerified = true;
                    _context.Users.Update(isUserExist);
                    await _context.SaveChangesAsync();
                    return Success<string>(ResponseMeassages.AccountVerified);
                }
                return BadRequest<string>(ResponseMeassages.OTPExpired);
            }
            catch (Exception)
            {
                return BadRequest<string>(ResponseMeassages.SomethingWentWrong);
            }
        }

        public async Task<Response<string>> sendVerificationOTP(string email)
        {
            try
            {
                var isUserExist = await _context.Users.Where(d => d.Email == email).FirstOrDefaultAsync();
                if (isUserExist == null)
                {
                    return BadRequest<string>(ResponseMeassages.NotFound);
                }
                if (isUserExist.isVerified)
                {
                    return BadRequest<string>(ResponseMeassages.AccountVerified);
                }
                var userVerification = new UserVerification
                {
                    UserId = isUserExist.UserId,
                    Otp = await GenerateRandomOTP(),
                    OtpExpiryTime = DateTime.Now.AddMinutes(2),
                };
                await _context.UserVerifications.AddAsync(userVerification);
                await _context.SaveChangesAsync();
                await _emailService.SendEmailAsync(isUserExist.Email, userVerification.Otp);
                return Success<string>(ResponseMeassages.EmailSentSuccessfully);
            }
            catch (Exception)
            {
                return BadRequest<string>(ResponseMeassages.SomethingWentWrong);
            }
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
