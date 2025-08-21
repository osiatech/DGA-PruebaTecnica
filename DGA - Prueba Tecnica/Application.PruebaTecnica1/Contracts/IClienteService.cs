

using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.DTOs.Cliente;
using Domain.DGA.Entities;

namespace Application.PruebaTecnica1.Contracts
{
    public interface IClienteService : IBaseService<ClienteDtoSave, ClienteDtoUpdate, ClienteDtoDelete>
    {
        public abstract ServiceResult GetClienteByClienteId(int IdCliente);
        public abstract ServiceResult DeleteClienteByClienteId(int IdCliente);
    }
}
