using System.ComponentModel.DataAnnotations;

namespace UMS.DAL.Models
{
    public class Course : BaseEntity
    {
        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10)]
        public int Credits { get; set; }

        public DayOfWeek Day { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Registration> Registrations
        { get; set; } = new List<Registration>();
    }
}