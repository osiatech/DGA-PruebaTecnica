

using Domain.DGA.Entities;
using Infraestructure.PruebaTecnica1.Context;
using Infraestructure.PruebaTecnica1.Core;
using Infraestructure.PruebaTecnica1.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.PruebaTecnica1.Repositories
{
    public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
    {
        private readonly PruebaTecnica1Context dbContext;


        public ClienteRepository(PruebaTecnica1Context dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }


        public List<Cliente> GetClienteByClienteId(int IdCliente)
        {
            var cliente = this.dbContext.Clientes.Where(cliente => cliente.IdCliente == IdCliente).ToList();
            return cliente;
        }


        public override List<Cliente> GetEntities()
        {
            var clientes = this.dbContext.Clientes.ToList();
            return clientes;
        }


        public override void Save(Cliente entity)
        {
            dbContext.Clientes.Add(entity);
            dbContext.SaveChanges();
        }


        public override void Update(Cliente entity)
        {
            var clienteToUpdate = base.GetEntity(entity.IdCliente);
            clienteToUpdate.NombreCompleto = entity.NombreCompleto;
            clienteToUpdate.Email = entity.Email;
            clienteToUpdate.Telefono = entity.Telefono;
            dbContext.Clientes.Update(clienteToUpdate);
            dbContext.SaveChanges();
        }


        public override void Delete(Cliente entity)
        {
            var clienteToDelete = base.GetEntity(entity.IdCliente);
            clienteToDelete.IdCliente = entity.IdCliente;
            this.dbContext.Clientes.Remove(clienteToDelete);
            this.dbContext.SaveChanges();
        }


        public int DeleteClienteByClienteId(int IdCliente)
        {
            var clienteToDelete = this.dbContext.Clientes.Where(cliente => cliente.IdCliente == IdCliente).ExecuteDelete();
            return clienteToDelete;
        }
    }
}