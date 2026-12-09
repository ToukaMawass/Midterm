using UMS.BLL.ApiResults;
using UMS.BLL.Dto;

namespace UMS.BLL.Services
{
    public interface IRegistrationService
    {
        Task<ApiResponse> GetAllRegistrations(
            int? studentId,
            int? semesterId,
            int? courseId,
            string? search,
            int page,
            int pageSize,
            bool descending);

        Task<ApiResponse> GetRegistrationById(int id);

        Task<ApiResponse> SaveRegistration(
            RegistrationRequestDto dto);

        Task<ApiResponse> DeleteRegistration(
            int id,
            byte[] rowVersion);

        Task<ApiResponse> GetStudentCredits(
            int studentId,
            int semesterId);

        Task<ApiResponse> CheckRegistration(
            RegistrationRequestDto dto);
    }
}