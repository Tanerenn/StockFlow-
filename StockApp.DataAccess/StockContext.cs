using Microsoft.EntityFrameworkCore;
using StockApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.DataAccess
{
    public class StockContext: DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-AIBV6P1\\SQLEXPRESS;Database=StockDb;Trusted_Connection=True;TrustServerCertificate=True;");


        }
    }
}
