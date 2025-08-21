

namespace Frotend.PruebaTecnica1.Models.Responses.Cliente
{
    public class ClienteDetailsResponse
    {
        public ClienteDetailsResponse()
        {
            this.Success = true;
        }

        public bool Success { get; set; }
        public string Message { get; set; } 
        public ClienteViewResult Data { get; set; }
    }
}
