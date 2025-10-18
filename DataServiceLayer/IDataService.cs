using System.Collections.Generic;

namespace Assignment4
{
    public interface IDataService
    {
        IList<Category> GetCategories();
        Category GetCategory(int id);
        IList<Product> GetProducts();
        Product GetProduct(int id);
        IList<Product> GetProductsByCategory(int categoryId);
        IList<ProductSearchModel> GetProductsByName(string search);

        Category CreateCategory(string name, string description);
        bool UpdateCategory(int id, string name, string description);
        bool DeleteCategory(int id);

        IList<ProductWithCategoryDto> GetProductByCategory(int categoryId);
        Order GetOrder(int orderId);
        IList<Order> GetOrders();
        IList<OrderDetails> GetOrderDetailsByOrderId(int orderId);
        IList<OrderDetails> GetOrderDetailsByProductId(int productId);
    }
}