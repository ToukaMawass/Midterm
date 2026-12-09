using System.ComponentModel.DataAnnotations;

namespace UMS.DAL.Models
{
    public class Registration : BaseEntity
    {
        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }

        public Course Course { get; set; } = null!;

        public int SemesterId { get; set; }

        public Semester Semester { get; set; } = null!;

        public DateTime RegistrationDate { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;//row
    }
}