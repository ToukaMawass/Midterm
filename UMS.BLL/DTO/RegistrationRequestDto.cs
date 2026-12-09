using System.ComponentModel.DataAnnotations;

namespace UMS.BLL.Dto
{
    public class RegistrationRequestDto
    {
        [Range(0, int.MaxValue)]
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int CourseId { get; set; }

        [Range(1, int.MaxValue)]
        public int SemesterId { get; set; }

        public byte[]? RowVersion { get; set; }
    }
}