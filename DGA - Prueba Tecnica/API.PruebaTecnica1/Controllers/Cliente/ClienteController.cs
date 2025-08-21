using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.DTOs.Cliente;
using Microsoft.AspNetCore.Mvc;

namespace API.PruebaTecnica1.Controllers.Cliente
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService clienteService;


        public ClienteController(IClienteService clienteService) //DIP
        {
            this.clienteService = clienteService;
        }


        [HttpGet("GetAllClientes")]
        public IActionResult GetAllClientes()
        {
            var serviceResult = clienteService.GetAll();

            if (!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            } else
            {
                return Ok(serviceResult);
            }

        }


        [HttpGet("GetClienteById")]
        public IActionResult GetClienteById(int id)
        {
            var serviceResult = clienteService.GetById(id);

            if (!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            }
            else
            {
                return Ok(serviceResult);
            }
        }


        [HttpGet("GetClienteByClienteId")]
        public IActionResult GetClienteByClienteId(int IdCliente)
        {
            var serviceResult = clienteService.GetClienteByClienteId(IdCliente);

            if (!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            } else
            {
                return Ok(serviceResult);
            }
        }


        [HttpPost("SaveCliente")]
        public IActionResult SaveCliente([FromBody] ClienteDtoSave clienteDtoSave)
        {
            var serviceResult = clienteService.Save(clienteDtoSave);

            if (!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            } else
            {
                return Ok(serviceResult);
            }
        }


        [HttpPut("UpdateCliente")]
        public IActionResult UpdateCliente([FromBody] ClienteDtoUpdate clienteDtoUpdate)
        {
            var serviceResult = clienteService.Update(clienteDtoUpdate);

            if (!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            } else
            {
                return Ok(serviceResult);
            }
        }


        [HttpDelete("DeleteCliente")]
        public IActionResult DeleteCliente(ClienteDtoDelete clienteDtoDelete)
        {
            var serviceResult = clienteService.Delete(clienteDtoDelete);

            if (!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            } else
            {
                return Ok(serviceResult);
            }
        }


        [HttpDelete("DeleteClienteByClienteId")]
        public IActionResult DeleteClienteByClienteId(int IdCliente)
        {
            var serviceResult = clienteService.DeleteClienteByClienteId(IdCliente);
            if(!serviceResult.Success)
            {
                return BadRequest(serviceResult);
            }else
            {
                return Ok(serviceResult);
            }
        }
    }
}
