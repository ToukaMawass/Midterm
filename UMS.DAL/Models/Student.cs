using System.ComponentModel.DataAnnotations;

namespace UMS.DAL.Models
{
    public class Student : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Fname { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Lname { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Registration> Registrations
        { get; set; } = new List<Registration>();
    }
}