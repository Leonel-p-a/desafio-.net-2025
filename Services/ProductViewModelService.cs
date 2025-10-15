using Cadastro.Interfaces;
using Cadastro.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace Cadastro.Services
{
    public class ProductViewModelService : IProductViewModelService
    {
        private readonly List<ProductViewModel> _products = new List<ProductViewModel>();

        public List<ProductViewModel> GetAll() => _products;

        public ProductViewModel Get(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Insert(ProductViewModel viewModel)
        {
            viewModel.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(viewModel);
        }

        public void Update(ProductViewModel viewModel)
        {
            var existing = Get(viewModel.Id);
            if (existing != null)
            {
                existing.Name = viewModel.Name;
                existing.Value = viewModel.Value;
                existing.ClientId = viewModel.ClientId;
            }
        }

        public void Delete(int id)
        {
            var existing = Get(id);
            if (existing != null) _products.Remove(existing);
        }
    }
}