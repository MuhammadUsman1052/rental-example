using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static RentalSystem.Base.Enums;

namespace RentalSystem.Models
{
    public class User : AuditableEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserRole userRole { get; set; }
        public bool isVerified { get; set; }
        public string PhoneNumber { get; set; }
        public string UserPic { get; set; }

    }
}
