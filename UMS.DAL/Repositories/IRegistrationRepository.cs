using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public interface IRegistrationRepository
    {
        Task<(List<Registration> Registrations, int TotalCount)>
            GetAllRegistrations(
                int? studentId,
                int? semesterId,
                int? courseId,
                string? search,
                int page,
                int pageSize,
                bool descending);

        Task<Registration?> GetRegistrationById(int id);

        Task<Student?> GetStudentById(int id);

        Task<Course?> GetCourseById(int id);

        Task<Semester?> GetSemesterById(int id);

        Task<bool> RegistrationExists(
            int studentId,
            int semesterId,
            int courseId,
            int excludeId);

        Task<bool> HasScheduleConflict(
            int studentId,
            int semesterId,
            Course course,
            int excludeId);

        Task<int> GetTotalCredits(
            int studentId,
            int semesterId,
            int excludeId);

        Task<Registration> AddRegistration(
            Registration registration);

        Task UpdateRegistration(
            Registration registration,
            byte[] rowVersion);

        Task DeleteRegistration(
            Registration registration,
            byte[] rowVersion);

        Task<T> ExecuteInTransaction<T>(
            Func<Task<T>> operation);
    }
}