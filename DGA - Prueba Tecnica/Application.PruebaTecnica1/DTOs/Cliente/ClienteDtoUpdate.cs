

using System.ComponentModel.DataAnnotations;

namespace Application.PruebaTecnica1.DTOs.Cliente
{
    public class ClienteDtoUpdate : ClienteDtoBase
    {
        [Key]
        public int IdCliente { get; set; }
    }
}