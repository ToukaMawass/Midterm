namespace UMS.BLL.ApiResults
{
    public class ApiResponse
    {
        public ApiResponseCode Status { get; set; }

        public string? Message { get; set; }

        public object? Data { get; set; }

        public ApiResponse(
            object? data,
            string? message,
            ApiResponseCode status)
        {
            Data = data;
            Message = message;
            Status = status;
        }

        public ApiResponse(object? data, string? message)
            : this(data, message, ApiResponseCode.Success)
        {
        }

        public ApiResponse(object? data)
            : this(data, null, ApiResponseCode.Success)
        {
        }

        public ApiResponse()
            : this(null, null, ApiResponseCode.Success)
        {
        }
    }
}