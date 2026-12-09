namespace UMS.BLL.Dto
{
    public class RegistrationResponseDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string CourseCode { get; set; } = string.Empty;

        public int Credits { get; set; }

        public DayOfWeek Day { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int SemesterId { get; set; }

        public string SemesterName { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}