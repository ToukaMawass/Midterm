using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Models;
using UMS.DAL.Repositories;

namespace UMS.BLL.Services
{
    public class RegistrationService
        : IRegistrationService
    {
        private readonly IRegistrationRepository
            _registrationRepository;

        private readonly IMapper _mapper;

        public RegistrationService(
            IRegistrationRepository registrationRepository,
            IMapper mapper)
        {
            _registrationRepository = registrationRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse> GetAllRegistrations(
            int? studentId,
            int? semesterId,
            int? courseId,
            string? search,
            int page,
            int pageSize,
            bool descending)
        {
            if (page < 1 || pageSize < 1 ||
                pageSize > 100 ||
                (long)(page - 1) * pageSize > int.MaxValue)
            {
                return new ApiResponse(
                    null,
                    "Invalid pagination values.",
                    ApiResponseCode.BadRequest);
            }

            if (studentId is <= 0 ||
                semesterId is <= 0 ||
                courseId is <= 0)
            {
                return new ApiResponse(
                    null,
                    "Invalid filter ID.",
                    ApiResponseCode.BadRequest);
            }

            var result =
                await _registrationRepository
                    .GetAllRegistrations(
                        studentId,
                        semesterId,
                        courseId,
                        search,
                        page,
                        pageSize,
                        descending);

            var registrations =
                _mapper.Map<List<RegistrationResponseDto>>(
                    result.Registrations);

            return new ApiResponse(new
            {
                Registrations = registrations,
                TotalCount = result.TotalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    (double)result.TotalCount / pageSize)
            });
        }

        public async Task<ApiResponse>
            GetRegistrationById(int id)
        {
            var registration =
                await _registrationRepository
                    .GetRegistrationById(id);

            if (registration == null)
            {
                return new ApiResponse(
                    null,
                    "Registration not found.",
                    ApiResponseCode.NotFound);
            }

            return new ApiResponse(
                _mapper.Map<RegistrationResponseDto>(
                    registration));
        }

        public async Task<ApiResponse> SaveRegistration(
            RegistrationRequestDto dto)
        {
            try
            {
                return await _registrationRepository
                    .ExecuteInTransaction(async () =>
                    {
                        bool isNew = dto.Id == 0;

                        Registration registration;

                        if (isNew)
                        {
                            registration = new Registration();
                        }
                        else
                        {
                            var existing =
                                await _registrationRepository
                                    .GetRegistrationById(dto.Id);

                            if (existing == null)
                            {
                                return new ApiResponse(
                                    null,
                                    "Registration not found.",
                                    ApiResponseCode.NotFound);
                            }

                            if (dto.RowVersion == null ||
                                dto.RowVersion.Length != 8)
                            {
                                return new ApiResponse(
                                    null,
                                    "Valid RowVersion is required.",
                                    ApiResponseCode.BadRequest);
                            }

                            if (!existing.RowVersion
                                .SequenceEqual(dto.RowVersion))
                            {
                                return new ApiResponse(
                                    null,
                                    "Registration was modified. Refresh and retry.",
                                    ApiResponseCode.Conflict);
                            }

                            registration = existing;
                        }

                        var validation =
                            await ValidateRegistration(dto);

                        if (validation.Status !=
                            ApiResponseCode.Success)
                        {
                            return validation;
                        }

                        _mapper.Map(dto, registration);

                        registration.ModifiedBy = 1;
                        registration.ModificationDate =
                            DateTime.UtcNow;

                        if (isNew)
                        {
                            registration.CreatedBy = 1;

                            registration.CreationDate =
                                DateTime.UtcNow;

                            registration.RegistrationDate =
                                DateTime.UtcNow;

                            await _registrationRepository
                                .AddRegistration(registration);
                        }
                        else
                        {
                            await _registrationRepository
                                .UpdateRegistration(
                                    registration,
                                    dto.RowVersion!);
                        }

                        var savedRegistration =
                            await _registrationRepository
                                .GetRegistrationById(
                                    registration.Id);

                        return new ApiResponse(
                            _mapper.Map<RegistrationResponseDto>(
                                savedRegistration!),

                            isNew
                                ? "Registration created successfully."
                                : "Registration updated successfully.",

                            isNew
                                ? ApiResponseCode.Created
                                : ApiResponseCode.Success);
                    });
            }
            catch (DbUpdateConcurrencyException)
            {
                return new ApiResponse(
                    null,
                    "Registration was modified by another user.",
                    ApiResponseCode.Conflict);
            }
            catch (DbUpdateException ex)
                when (ex.GetBaseException() is SqlException sql &&
                    (sql.Number == 2601 ||
                     sql.Number == 2627))
            {
                return new ApiResponse(
                    null,
                    "Duplicate registration detected.",
                    ApiResponseCode.Conflict);
            }
            catch (DbUpdateException ex)
                when (ex.GetBaseException() is SqlException sql &&
                    sql.Number == 547)
            {
                return new ApiResponse(
                    null,
                    "A referenced record no longer exists.",
                    ApiResponseCode.Conflict);
            }
            catch (Exception ex)
                when (ex.GetBaseException() is SqlException sql &&
                    sql.Number == 1205)
            {
                return new ApiResponse(
                    null,
                    "Concurrent registration conflict. Please retry.",
                    ApiResponseCode.Conflict);
            }
        }

        private async Task<ApiResponse> ValidateRegistration(
            RegistrationRequestDto dto)
        {
            if (dto.Id < 0 ||
                dto.StudentId <= 0 ||
                dto.CourseId <= 0 ||
                dto.SemesterId <= 0)
            {
                return new ApiResponse(
                    null,
                    "Invalid registration IDs.",
                    ApiResponseCode.BadRequest);
            }

            var student =
                await _registrationRepository
                    .GetStudentById(dto.StudentId);

            if (student == null)
            {
                return new ApiResponse(
                    null,
                    "Student does not exist.",
                    ApiResponseCode.BadRequest);
            }

            if (!student.IsActive)
            {
                return new ApiResponse(
                    null,
                    "Student is inactive.",
                    ApiResponseCode.Conflict);
            }

            var course =
                await _registrationRepository
                    .GetCourseById(dto.CourseId);

            if (course == null)
            {
                return new ApiResponse(
                    null,
                    "Course does not exist.",
                    ApiResponseCode.BadRequest);
            }

            if (!course.IsActive)
            {
                return new ApiResponse(
                    null,
                    "Course is inactive.",
                    ApiResponseCode.Conflict);
            }

            var semester =
                await _registrationRepository
                    .GetSemesterById(dto.SemesterId);

            if (semester == null)
            {
                return new ApiResponse(
                    null,
                    "Semester does not exist.",
                    ApiResponseCode.BadRequest);
            }

            if (!semester.IsActive)
            {
                return new ApiResponse(
                    null,
                    "Semester is inactive.",
                    ApiResponseCode.Conflict);
            }

            var now = DateTime.UtcNow;

            if (now < semester.RegistrationStartDate ||
                now > semester.RegistrationEndDate)
            {
                return new ApiResponse(
                    null,
                    "Registration period is closed.",
                    ApiResponseCode.Conflict);
            }

            if (course.StartTime >= course.EndTime ||
                course.Credits <= 0 ||
                semester.MaxCredits <= 0)
            {
                return new ApiResponse(
                    null,
                    "Invalid course or semester configuration.",
                    ApiResponseCode.Conflict);
            }

            bool duplicate =
                await _registrationRepository
                    .RegistrationExists(
                        dto.StudentId,
                        dto.SemesterId,
                        dto.CourseId,
                        dto.Id);

            if (duplicate)
            {
                return new ApiResponse(
                    null,
                    "Student is already registered for this course.",
                    ApiResponseCode.Conflict);
            }

            bool scheduleConflict =
                await _registrationRepository
                    .HasScheduleConflict(
                        dto.StudentId,
                        dto.SemesterId,
                        course,
                        dto.Id);

            if (scheduleConflict)
            {
                return new ApiResponse(
                    null,
                    "Course schedule conflict detected.",
                    ApiResponseCode.Conflict);
            }

            int currentCredits =
                await _registrationRepository
                    .GetTotalCredits(
                        dto.StudentId,
                        dto.SemesterId,
                        dto.Id);

            if (currentCredits + course.Credits >
                semester.MaxCredits)
            {
                return new ApiResponse(
                    null,
                    "Maximum semester credits exceeded.",
                    ApiResponseCode.Conflict);
            }

            return new ApiResponse(
                new
                {
                    CurrentCredits = currentCredits,
                    CourseCredits = course.Credits,
                    TotalCredits =
                        currentCredits + course.Credits,
                    MaxCredits = semester.MaxCredits
                },
                "Registration is allowed.",
                ApiResponseCode.Success);
        }

        public async Task<ApiResponse> CheckRegistration(
            RegistrationRequestDto dto)
        {
            if (dto.Id > 0)
            {
                var existing =
                    await _registrationRepository
                        .GetRegistrationById(dto.Id);

                if (existing == null)
                {
                    return new ApiResponse(
                        null,
                        "Registration not found.",
                        ApiResponseCode.NotFound);
                }
            }

            return await ValidateRegistration(dto);
        }

        public async Task<ApiResponse> GetStudentCredits(
            int studentId,
            int semesterId)
        {
            var student =
                await _registrationRepository
                    .GetStudentById(studentId);

            var semester =
                await _registrationRepository
                    .GetSemesterById(semesterId);

            if (student == null || semester == null)
            {
                return new ApiResponse(
                    null,
                    "Student or semester not found.",
                    ApiResponseCode.NotFound);
            }

            int totalCredits =
                await _registrationRepository
                    .GetTotalCredits(
                        studentId,
                        semesterId,
                        0);

            return new ApiResponse(new
            {
                StudentId = studentId,
                SemesterId = semesterId,
                TotalCredits = totalCredits,
                MaxCredits = semester.MaxCredits,
                RemainingCredits = Math.Max(
                    0,
                    semester.MaxCredits - totalCredits)
            });
        }

        public async Task<ApiResponse> DeleteRegistration(
            int id,
            byte[] rowVersion)
        {
            try
            {
                var registration =
                    await _registrationRepository
                        .GetRegistrationById(id);

                if (registration == null)
                {
                    return new ApiResponse(
                        null,
                        "Registration not found.",
                        ApiResponseCode.NotFound);
                }

                if (rowVersion == null ||
                    rowVersion.Length != 8)
                {
                    return new ApiResponse(
                        null,
                        "Valid RowVersion is required.",
                        ApiResponseCode.BadRequest);
                }

                if (!registration.RowVersion
                    .SequenceEqual(rowVersion))
                {
                    return new ApiResponse(
                        null,
                        "Registration was modified. Refresh and retry.",
                        ApiResponseCode.Conflict);
                }

                await _registrationRepository
                    .DeleteRegistration(
                        registration,
                        rowVersion);

                return new ApiResponse(
                    null,
                    null,
                    ApiResponseCode.NoContent);
            }
            catch (DbUpdateConcurrencyException)
            {
                return new ApiResponse(
                    null,
                    "Concurrent modification detected.",
                    ApiResponseCode.Conflict);
            }
            catch (Exception ex)
                when (ex.GetBaseException() is SqlException sql &&
                    sql.Number == 1205)
            {
                return new ApiResponse(
                    null,
                    "Concurrent registration conflict. Please retry.",
                    ApiResponseCode.Conflict);
            }
        }
    }
}