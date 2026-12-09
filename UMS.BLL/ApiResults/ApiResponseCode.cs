namespace UMS.BLL.ApiResults
{
    public enum ApiResponseCode
    {
        Success = 200,
        Created = 201,
        NoContent = 204,
        BadRequest = 400,
        NotFound = 404,
        Conflict = 409,
        InternalServerError = 500
    }
}