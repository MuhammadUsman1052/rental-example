using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentalSystem.Models
{
    public class UserVerification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public long Otp { get; set; }
        public DateTime OtpExpiryTime { get; set; }
        public long ForgotPasswordOtp { get; set; }
        public DateTime ForgotPasswordOtpExpiryTime { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
