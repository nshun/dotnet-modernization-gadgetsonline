using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GadgetsOnline.Models;
using Microsoft.EntityFrameworkCore;

namespace GadgetsOnline.Services
{
    public class Inventory
    {
        private readonly GadgetsOnlineEntities store;

        public Inventory(GadgetsOnlineEntities context)
        {
            store = context;
        }

        public List<Product> GetBestSellers(int count) 
        {
            return store.Products
                    .Include(p => p.Category)
                    .Take(count)
                    .ToList();                                            
        }

        public List<Category> GetAllCategories()
        {
            return store.Categories.ToList();
        }

        public List<Product> GetAllProductsInCategory(string category)
        {
            return store.Products
                    .Include(p => p.Category)
                    .Where(p => p.Category.Name == category)
                    .ToList();
        }

        public Product GetProductById(int id)
        {
            return store.Products
                   .Include(p => p.Category)
                   .Where(p => p.ProductId == id)
                   .FirstOrDefault();
        }

        internal string GetProductNameById(int id)
        {
            return store.Products
                   .Where(p => p.ProductId == id)
                   .FirstOrDefault().Name;
        }
    }
}