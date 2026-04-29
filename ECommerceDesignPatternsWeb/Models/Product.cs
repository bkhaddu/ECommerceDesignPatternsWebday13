namespace ECommerceDesignPatternsWeb.Models
{
    public abstract class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public abstract string GetProductDetails();
    }

    public class Electronics : Product
    {
        public override string GetProductDetails()
        {
            return $"Electronics: {Name}, Price: ₹{Price}";
        }
    }

    public class Clothing : Product
    {
        public override string GetProductDetails()
        {
            return $"Clothing: {Name}, Price: ₹{Price}";
        }
    }
}