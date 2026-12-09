using Microsoft.AspNetCore.Mvc;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.BLL.Services;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService
            _registrationService;

        public RegistrationController(
            IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRegistrations(
            [FromQuery] int? studentId = null,
            [FromQuery] int? semesterId = null,
            [FromQuery] int? courseId = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool descending = false)
        {
            try
            {
                var response =
                    await _registrationService
                        .GetAllRegistrations(
                            studentId,
                            semesterId,
                            courseId,
                            search,
                            page,
                            pageSize,
                            descending);

                return Result(response);
            }
            catch (Exception ex)
            {
                return ServerError(ex);
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRegistrationById(
            int id)
        {
            try
            {
                return Result(
                    await _registrationService
                        .GetRegistrationById(id));
            }
            catch (Exception ex)
            {
                return ServerError(ex);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveRegistration(
            [FromBody] RegistrationRequestDto dto)
        {
            try
            {
                return Result(
                    await _registrationService
                        .SaveRegistration(dto));
            }
            catch (Exception ex)
            {
                return ServerError(ex);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRegistration(
            int id,
            [FromQuery] string rowVersion)
        {
            try
            {
                byte[] version;

                try
                {
                    version = Convert.FromBase64String(
                        rowVersion);
                }
                catch (FormatException)
                {
                    return BadRequest(
                        new ApiResponse(
                            null,
                            "Invalid RowVersion.",
                            ApiResponseCode.BadRequest));
                }

                return Result(
                    await _registrationService
                        .DeleteRegistration(
                            id,
                            version));
            }
            catch (Exception ex)
            {
                return ServerError(ex);
            }
        }

        [HttpGet("credits")]
        public async Task<IActionResult> GetStudentCredits(
            [FromQuery] int studentId,
            [FromQuery] int semesterId)
        {
            try
            {
                return Result(
                    await _registrationService
                        .GetStudentCredits(
                            studentId,
                            semesterId));
            }
            catch (Exception ex)
            {
                return ServerError(ex);
            }
        }

        [HttpPost("check")]
        public async Task<IActionResult> CheckRegistration(
            [FromBody] RegistrationRequestDto dto)
        {
            try
            {
                return Result(
                    await _registrationService
                        .CheckRegistration(dto));
            }
            catch (Exception ex)
            {
                return ServerError(ex);
            }
        }

        private IActionResult Result(ApiResponse response)
        {
            if (response.Status ==
                ApiResponseCode.NoContent)
            {
                return NoContent();
            }

            return StatusCode(
                (int)response.Status,
                response);
        }

        private IActionResult ServerError(Exception ex)
        {
            Console.WriteLine(ex);

            return Result(
                new ApiResponse(
                    null,
                    "Unexpected server error.",
                    ApiResponseCode.InternalServerError));
        }
    }
}