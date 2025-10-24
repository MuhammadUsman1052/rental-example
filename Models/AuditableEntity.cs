namespace RentalSystem.Models
{
    public class AuditableEntity
    {
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? updatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
