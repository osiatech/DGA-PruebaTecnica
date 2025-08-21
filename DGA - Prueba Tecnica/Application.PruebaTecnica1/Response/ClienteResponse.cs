

using Application.PruebaTecnica1.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.PruebaTecnica1.Response
{
    public class ClienteResponse : ServiceResult
    {
        [Key]
        public int IdCliente { get; set; }
    }
}
