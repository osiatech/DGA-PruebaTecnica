

namespace Frotend.PruebaTecnica1.Models.Responses.Base
{
    public class BaseResponse
    {
        public BaseResponse()
        {
            this.Success = true;
        }
        public bool Success { get; set; }
        public string Message { get; set; }
        public dynamic Data { get; set; }
    }
}
