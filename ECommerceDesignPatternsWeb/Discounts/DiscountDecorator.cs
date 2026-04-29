namespace ECommerceDesignPatternsWeb.Discounts
{
    public interface IDiscount
    {
        decimal ApplyDiscount(decimal amount);
    }

    public class NoDiscount : IDiscount
    {
        public decimal ApplyDiscount(decimal amount)
        {
            return amount;
        }
    }

    public class SeasonalDiscount : IDiscount
    {
        private readonly IDiscount _discount;

        public SeasonalDiscount(IDiscount discount)
        {
            _discount = discount;
        }

        public decimal ApplyDiscount(decimal amount)
        {
            decimal discountedAmount = _discount.ApplyDiscount(amount);
            return discountedAmount - 100;
        }
    }

    public class CouponDiscount : IDiscount
    {
        private readonly IDiscount _discount;

        public CouponDiscount(IDiscount discount)
        {
            _discount = discount;
        }

        public decimal ApplyDiscount(decimal amount)
        {
            decimal discountedAmount = _discount.ApplyDiscount(amount);
            return discountedAmount * 0.90m;
        }
    }
}