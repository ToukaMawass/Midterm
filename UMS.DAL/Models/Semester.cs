using System.ComponentModel.DataAnnotations;

namespace UMS.DAL.Models
{
    public class Semester : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime RegistrationStartDate { get; set; }

        public DateTime RegistrationEndDate { get; set; }

        public bool IsActive { get; set; } = true;

        public int MaxCredits { get; set; } = 18;

        public ICollection<Registration> Registrations
        { get; set; } = new List<Registration>();
    }
}