

using System.ComponentModel.DataAnnotations;

namespace Domain.DGA.Entities
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}