using StockApp.DataAccess;
using StockApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Business
{
    public class ProductManager
    {
        private readonly ProductRepository _repo = new();

        public List<Product> GetAll() => _repo.GetAll();

        public void Add(Product product)
        {
            if(product.Quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }

            if(string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }
            _repo.Add(product);
        }

        public void Update(Product product)
        {
            if(product.Quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.");
            }
            _repo.Update(product);
        }

        public void Delete(int id) => _repo.Delete(id);
    }
}

