

using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.DTOs.Cliente;
using Domain.DGA.Entities;
using Infraestructure.PruebaTecnica1.Context;
using Infraestructure.PruebaTecnica1.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Reflection;

namespace Application.PruebaTecnica1.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository clienteRepository;
        private readonly PruebaTecnica1Context dbContext;
        private readonly ServiceResult serviceResult;
        //private readonly ILogger<ClienteService> logger;
        //private readonly IConfiguration configuration;

        public ClienteService(IClienteRepository clienteRepository, PruebaTecnica1Context dbContext, ServiceResult serviceResult)
        {
            this.clienteRepository = clienteRepository;
            this.dbContext = dbContext;
            this.serviceResult = serviceResult;
        }


        public ServiceResult Delete(ClienteDtoDelete clienteDtoDelete)
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                Cliente cliente = new Cliente()
                {
                    IdCliente = clienteDtoDelete.IdCliente
                };
                this.clienteRepository.Delete(cliente);
                serviceResult.Data = cliente;
                serviceResult.Message = "Cliente Deleted Successfully";

            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                string errorDescription = exception.Message;
                serviceResult.Message = $"Something went wrong when trying to delete cliente. Error Description: {errorDescription}";
            }
            return serviceResult;
        }


        public ServiceResult DeleteClienteByClienteId(int IdCliente)
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                var clienteToDelete = this.dbContext.Clientes.Find(IdCliente);
                var cliente = this.clienteRepository.DeleteClienteByClienteId(IdCliente);
                serviceResult.Data = clienteToDelete;
                serviceResult.Message = "Cliente Deleted Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong trying to delete cliente. Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult GetAll()
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                var clientes = this.clienteRepository.GetEntities().Select(cliente =>
                new ClienteDtoGetAll()
                {
                    IdCliente = cliente.IdCliente,
                    NombreCompleto = cliente.NombreCompleto,
                    Email = cliente.Email,
                    Telefono = cliente.Telefono
                });
                serviceResult.Data = clientes;
                serviceResult.Message = "The Operation Was Executed Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                var errorDescription = exception.Message;
                serviceResult.Message = $"Something went wrong when trying to get all the clientes. Error Description: {errorDescription}";
                serviceResult.Data = null;
            }
            return serviceResult;
        }


        public ServiceResult GetById(int id)
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                var cliente = this.clienteRepository.GetEntity(id);

                ClienteDtoGetAll clienteDtoGetAll = new ClienteDtoGetAll()
                {
                    IdCliente = cliente.IdCliente,
                    NombreCompleto = cliente.NombreCompleto,
                    Email = cliente.Email,
                    Telefono = cliente.Telefono
                };
                serviceResult.Data = clienteDtoGetAll;
                serviceResult.Message = "Cliente Returned Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = "Something went wrong trying to get the cliente";
            }
            return serviceResult;
        }


        public ServiceResult GetClienteByClienteId(int IdCliente)
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                var cliente = this.clienteRepository.GetClienteByClienteId(IdCliente);
                serviceResult.Data = cliente;
                serviceResult.Message = "Cliente Returned Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                serviceResult.Message = $"Something went wrong when trying to return the cliente. Error Description: {exception.Message}";
            }
            return serviceResult;
        }


        public ServiceResult Save(ClienteDtoSave clienteDtoSave)
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                Cliente cliente = new Cliente()
                {
                    NombreCompleto = clienteDtoSave.NombreCompleto,
                    Email = clienteDtoSave.Email,
                    Telefono = clienteDtoSave.Telefono
                };
                this.clienteRepository.Save(cliente);
                serviceResult.Data = cliente;
                serviceResult.Message = "Cliente Saved Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                string errorDescription = exception.Message;
                serviceResult.Message = $"Something went wrong when trying to save the cliente. Error Description: {errorDescription}";
            }
            return serviceResult;
        }


        public ServiceResult Update(ClienteDtoUpdate clienteDtoUpdate)
        {
            //ServiceResult serviceResult = new ServiceResult();

            try
            {
                Cliente cliente = new Cliente()
                {
                    IdCliente = clienteDtoUpdate.IdCliente,
                    NombreCompleto = clienteDtoUpdate.NombreCompleto,
                    Email = clienteDtoUpdate.Email,
                    Telefono = clienteDtoUpdate.Telefono
                };
                var clienteFound = dbContext.Clientes.Find(cliente.IdCliente);
                this.clienteRepository.Update(cliente);
                serviceResult.Data = cliente;
                serviceResult.Message = "Cliente Updated Successfully";
            }
            catch(Exception exception)
            {
                serviceResult.Success = false;
                string errorDescription = exception.Message;
                serviceResult.Message = $"Something went wrong when trying to update the cliente. Error Description: {errorDescription}";
            }
            return serviceResult;
        }
    }
}
