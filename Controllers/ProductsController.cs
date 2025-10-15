using Cadastro.Interfaces;
using Cadastro.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Cadastro.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductViewModelService _productService;
        private readonly IClientViewModelService _clientService;

        public ProductsController(IProductViewModelService productService, IClientViewModelService clientService)
        {
            _productService = productService;
            _clientService = clientService;
        }

        // GET: Products
        public ActionResult Index()
        {
            var products = _productService.GetAll();
            var productsWithClient = products.Select(p =>
            {
                var client = _clientService.Get(p.ClientId);
                p.ClientName = client.Name + " " + client.LastName;
                p.Available = client.Ative;
                return p;
            }).ToList();

            return View(productsWithClient);
        }

        // GET: Products/Details/5
        public ActionResult Details(int id)
        {
            var product = _productService.Get(id);
            var client = _clientService.Get(product.ClientId);
            product.ClientName = client.Name + " " + client.LastName;
            product.Available = client.Ative;
            return View(product);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            ViewBag.Clients = _clientService.GetAll().Where(c => c.Ative).ToList();
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _productService.Insert(viewModel);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clients = _clientService.GetAll().Where(c => c.Ative).ToList();
            return View(viewModel);
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int id)
        {
            var product = _productService.Get(id);
            var clients = _clientService.GetAll().Where(c => c.Ative).ToList();

            ViewBag.Clients = clients;

            var client = _clientService.Get(product.ClientId);
            ViewBag.ClientIsInactive = client != null && !client.Ative;
            ViewBag.ClientName = client != null ? $"{client.Name} {client.LastName}" : "Cliente desconhecido";

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _productService.Update(viewModel);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clients = _clientService.GetAll().Where(c => c.Ative).ToList();
            return View(viewModel);
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int id)
        {
            var product = _productService.Get(id);
            var client = _clientService.Get(product.ClientId);
            product.ClientName = client.Name + " " + client.LastName;
            product.Available = client.Ative;
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, ProductViewModel viewModel)
        {
            _productService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}