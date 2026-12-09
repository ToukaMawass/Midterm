using System.Data;
using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public class RegistrationRepository
        : IRegistrationRepository
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Registration> Registrations,
            int TotalCount)> GetAllRegistrations(
                int? studentId,
                int? semesterId,
                int? courseId,
                string? search,
                int page,
                int pageSize,
                bool descending)
        {
            var query = _context.registrations
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .AsNoTracking()
                .AsQueryable();

            if (studentId.HasValue)
                query = query.Where(r =>
                    r.StudentId == studentId.Value);

            if (semesterId.HasValue)
                query = query.Where(r =>
                    r.SemesterId == semesterId.Value);

            if (courseId.HasValue)
                query = query.Where(r =>
                    r.CourseId == courseId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(r =>
                    r.Student.Fname.Contains(search) ||
                    r.Student.Lname.Contains(search) ||
                    r.Course.Name.Contains(search) ||
                    r.Course.Code.Contains(search) ||
                    r.Semester.Name.Contains(search));

            int totalCount = await query.CountAsync();

            query = descending
                ? query.OrderByDescending(r => r.Id)
                : query.OrderBy(r => r.Id);

            var registrations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (registrations, totalCount);
        }

        public async Task<Registration?>
            GetRegistrationById(int id)
        {
            return await _context.registrations
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.students
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Course?> GetCourseById(int id)
        {
            return await _context.courses
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Semester?> GetSemesterById(int id)
        {
            return await _context.semesters
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> RegistrationExists(
            int studentId,
            int semesterId,
            int courseId,
            int excludeId)
        {
            return await _context.registrations.AnyAsync(r =>
                r.StudentId == studentId &&
                r.SemesterId == semesterId &&
                r.CourseId == courseId &&
                r.Id != excludeId);
        }

        public async Task<bool> HasScheduleConflict(
            int studentId,
            int semesterId,
            Course course,
            int excludeId)
        {
            return await _context.registrations.AnyAsync(r =>
                r.StudentId == studentId &&
                r.SemesterId == semesterId &&
                r.Id != excludeId &&
                r.Course.Day == course.Day &&
                r.Course.StartTime < course.EndTime &&
                course.StartTime < r.Course.EndTime);
        }

        public async Task<int> GetTotalCredits(
            int studentId,
            int semesterId,
            int excludeId)
        {
            return await _context.registrations
                .Where(r =>
                    r.StudentId == studentId &&
                    r.SemesterId == semesterId &&
                    r.Id != excludeId)
                .SumAsync(r => r.Course.Credits);
        }

        public async Task<Registration> AddRegistration(
            Registration registration)
        {
            _context.registrations.Add(registration);

            await _context.SaveChangesAsync();

            return registration;
        }

        public async Task UpdateRegistration(
            Registration registration,
            byte[] rowVersion)
        {
            _context.Entry(registration)
                .Property(r => r.RowVersion)
                .OriginalValue = rowVersion;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteRegistration(
            Registration registration,
            byte[] rowVersion)
        {
            _context.Entry(registration)
                .Property(r => r.RowVersion)
                .OriginalValue = rowVersion;

            _context.registrations.Remove(registration);

            await _context.SaveChangesAsync();
        }

        public async Task<T> ExecuteInTransaction<T>(
            Func<Task<T>> operation)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var result = await operation();

                await transaction.CommitAsync();

                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}