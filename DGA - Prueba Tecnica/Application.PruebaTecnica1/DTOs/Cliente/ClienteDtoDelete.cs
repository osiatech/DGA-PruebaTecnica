

using System.ComponentModel.DataAnnotations;

namespace Application.PruebaTecnica1.DTOs.Cliente
{
   public class ClienteDtoDelete
    {
        [Key]
        public int IdCliente { get; set; }

        public static implicit operator ClienteDtoDelete(Domain.DGA.Entities.Cliente v)
        {
            throw new NotImplementedException();
        }
    }
}
