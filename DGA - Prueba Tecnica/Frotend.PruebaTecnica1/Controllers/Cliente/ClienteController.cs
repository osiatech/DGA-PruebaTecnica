

using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.DTOs.Cliente;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace Frotend.PruebaTecnica1.Controllers.Cliente
{
    public class ClienteController : Controller
    {
        private readonly IClienteService clienteService;

        public ClienteController(IClienteService clienteService)
        {
            this.clienteService = clienteService;
        }


        // Get: ClienteController
        public ActionResult Index()
        {
            var serviceResult = clienteService.GetAll();

            if(!serviceResult.Success)
            {
                ViewBag.Messages = serviceResult.Message;
                return View();
            }else
            {
                return View(serviceResult.Data);
            }
        }


        // Get: ClienteController/Details/2
        public ActionResult Details(int id)
        {
            var serviceResult = clienteService.GetById(id);

            if(!serviceResult.Success)
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }else
            {
                return View(serviceResult.Data);
            }
        }


        // Get: ClienteController/Create
        public ActionResult Create()
        {
            return View();
        }


        // POST: ClienteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ClienteDtoSave clienteDtoSave)
        {
            ServiceResult serviceResult = new ServiceResult();

            try
            {
                serviceResult = clienteService.Save(clienteDtoSave);

                if(!serviceResult.Success)
                {
                    ViewBag.Message = serviceResult.Message;
                    return View();
                }else
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
        }


        // GET: ClienteController/Edit/5
        public ActionResult Edit(int id)
        {
            var serviceResult = clienteService.GetById(id);

            try
            {
                if(!serviceResult.Success)
                {
                    ViewBag.Message = serviceResult.Message;
                    return View();
                }else
                {
                    var data = (ClienteDtoGetAll)serviceResult.Data;

                    ClienteDtoUpdate clienteDtoUpdate = new ClienteDtoUpdate()
                    {
                        IdCliente = data.IdCliente,
                        NombreCompleto = data.NombreCompleto,
                        Email = data.Email,
                        Telefono = data.Telefono
                    };

                    return View(clienteDtoUpdate);
                }
            }
            catch
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
        }


        // POST: ClienteController/Edit2
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ClienteDtoUpdate clienteDtoUpdate)
        {
            var serviceResult = clienteService.Update(clienteDtoUpdate);

            try
            {
                if(!serviceResult.Success)
                {
                    ViewBag.Message = serviceResult.Message;
                    return View();
                }else
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                ViewBag.Message = serviceResult.Message;
                return View();
            }
        }
    }
}
