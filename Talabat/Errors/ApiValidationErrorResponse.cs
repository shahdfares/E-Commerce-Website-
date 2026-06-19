namespace Talabat.APIs.Errors
{
    public class ApiValidationErrorResponse : ApiResponse    
    {
        public IEnumerable<string> Errors { get; set; }    // Dictionary

        public ApiValidationErrorResponse() : base(400)           // Bad Request
        {
            Errors = new List<string>();
        }
    }
}
