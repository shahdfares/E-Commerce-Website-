
namespace Talabat.APIs.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public ApiResponse(int statusCode , string? message = null)
        {
            StatusCode = statusCode ;

            Message = message ?? GetMessageFromStatusCode(statusCode);
        }

        private string? GetMessageFromStatusCode(int statusCode)
        {
            return statusCode switch
            {
                // C# 0.8
                400 => "Bad Request",
                401 => "UnAuthorized",
                404 => "Not Found",
                500 => "Internal Server Error",
                _=> null
            };
        }
    }
}
