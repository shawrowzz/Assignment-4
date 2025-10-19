using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Assignment4
{
    public class DataService : IDataService
    {
        private readonly NorthwindContext _db;

        public DataService()
        {
            _db = new NorthwindContext();
        }

        public IList<Category> GetCategories()
        {
            return _db.Categories.ToList();
        }

        public Category GetCategory(int id)
        {
            var category = _db.Categories.FirstOrDefault(x => x.Id == id);
            if (category == null)
                throw new ArgumentException("Category not found");
            return category;
        }

        public IList<Product> GetProducts()
        {
            return _db.Products.Include(p => p.Category).ToList();
        }

        public Product GetProduct(int id)
        {
            var product = _db.Products
                .Include(p => p.Category)
                .FirstOrDefault(x => x.Id == id);
            if (product == null)
                throw new ArgumentException("Product not found");
            return product;
        }

        public IList<Product> GetProductsByCategory(int categoryId)
        {
            return _db.Products
                .Include(p => p.Category)
                .Where(x => x.CategoryId == categoryId)
                .ToList();
        }

        public IList<ProductSearchModel> GetProductByName(string search)
        {
            return _db.Products
                .Include(p => p.Category)
                .Where(x => x.Name.ToLower().Contains(search.ToLower()))
                .Select(x => new ProductSearchModel
                {
                    ProductName = x.Name,
                    CategoryName = x.Category.Name
                })
                .ToList();
        }

       

        public IList<ProductWithCategoryDto> GetProductByCategory(int categoryId)
        {
            return _db.Products
                .Include(p => p.Category)
                .Where(x => x.CategoryId == categoryId)
                .Select(x => new ProductWithCategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    UnitPrice = x.UnitPrice,
                    QuantityPerUnit = x.QuantityPerUnit,
                    UnitsInStock = x.UnitsInStock,
                    CategoryName = x.Category.Name
                })
                .ToList();
        }

        public Order GetOrder(int orderId)
        {
            return _db.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .ThenInclude(p => p.Category)
                .FirstOrDefault(o => o.Id == orderId);
        }

        public IList<Order> GetOrders()
        {
            return _db.Orders.ToList();
        }

        public IList<OrderDetails> GetOrderDetailsByOrderId(int orderId)
        {
            return _db.OrderDetails
                .Include(od => od.Product)
                .Where(od => od.OrderId == orderId)
                .ToList();
        }

        public IList<OrderDetails> GetOrderDetailsByProductId(int productId)
        {
            return _db.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .Where(od => od.ProductId == productId)
                .OrderBy(od => od.Order.Date) // Order by date instead of OrderId
                .ToList();
        }

        public Category CreateCategory(string name, string description)
        {
            var maxId = _db.Categories.Max(x => (int?)x.Id) ?? 0;
            var category = new Category
            {
                Id = maxId + 1,
                Name = name,
                Description = description
            };
            _db.Categories.Add(category);
            _db.SaveChanges();
            return category;
        }

        public bool UpdateCategory(int id, string name, string description)
        {
            var category = _db.Categories.FirstOrDefault(x => x.Id == id);
            if (category == null)
                return false;

            category.Name = name;
            category.Description = description;
            _db.SaveChanges();
            return true;
        }

        public bool DeleteCategory(int id)
        {
            var category = _db.Categories.FirstOrDefault(x => x.Id == id);
            if (category == null)
                return false;

            _db.Categories.Remove(category);
            _db.SaveChanges();
            return true;
        }
    }
}