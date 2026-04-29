using ECommerceDesignPatternsWeb.Models;

namespace ECommerceDesignPatternsWeb.Orders
{
    public class Order
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal FinalAmount { get; set; }
    }

    public class OrderBuilder
    {
        private readonly Order _order = new Order();

        public OrderBuilder SetProduct(Product product)
        {
            _order.Product = product;
            return this;
        }

        public OrderBuilder SetQuantity(int quantity)
        {
            _order.Quantity = quantity;
            return this;
        }

        public OrderBuilder SetFinalAmount(decimal amount)
        {
            _order.FinalAmount = amount;
            return this;
        }

        public Order Build()
        {
            return _order;
        }
    }
}