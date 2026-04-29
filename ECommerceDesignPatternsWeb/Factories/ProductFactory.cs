using ECommerceDesignPatternsWeb.Models;

namespace ECommerceDesignPatternsWeb.Factories
{
    public class ProductFactory
    {
        public Product CreateProduct(string type, string name, decimal price)
        {
            Product product;

            if (type == "electronics")
            {
                product = new Electronics();
            }
            else if (type == "clothing")
            {
                product = new Clothing();
            }
            else
            {
                throw new Exception("Invalid product type");
            }

            product.Name = name;
            product.Price = price;

            return product;
        }
    }
}