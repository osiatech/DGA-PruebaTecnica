

using Domain.DGA.Entities;
using Domain.PruebaTecnica1.Repository;

namespace Infraestructure.PruebaTecnica1.Interfaces
{
    public interface IClienteRepository : IBaseRepository<Cliente>
    {
        public abstract List<Cliente> GetClienteByClienteId(int IdCliente);
        public abstract int DeleteClienteByClienteId(int IdCliente);
    }
}
