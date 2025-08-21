

using System.ComponentModel.DataAnnotations;

namespace Frotend.PruebaTecnica1.Models.Responses.Cliente
{
    public class ClienteListResponse
    {
        public ClienteListResponse()
        {
            this.Success = true;
        }
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<ClienteViewResult> Data { get; set; }
    }


    public class ClienteViewResult
    {
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
