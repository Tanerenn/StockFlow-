using Microsoft.EntityFrameworkCore;
using StockApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.DataAccess
{
    public class ProductRepository
    {
        public List<Product> GetAll()
        {
            using var context = new StockContext();
            return context.Products.Include(p => p.Category).ToList();
        }

        public void Add(Product product)
        {
            using var context = new StockContext();
            context.Products.Add(product);
            context.SaveChanges();
        }

        public void Update(Product product)
        {
            using var context = new StockContext();
            context.Products.Update(product);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new StockContext();
            var product = context.Products.Find(id);
            if(product != null)
            {
                context.Products.Remove(product);
                context.SaveChanges();
            }
        }
    }
}
