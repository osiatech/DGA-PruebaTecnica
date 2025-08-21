

namespace Application.PruebaTecnica1.DTOs.Cliente
{
    public abstract class ClienteDtoBase
    {
        public string NombreCompleto { set; get; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
