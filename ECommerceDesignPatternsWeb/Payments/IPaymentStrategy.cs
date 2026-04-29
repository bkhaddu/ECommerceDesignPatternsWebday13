namespace ECommerceDesignPatternsWeb.Payments
{
    public interface IPaymentStrategy
    {
        string Pay(decimal amount);
    }

    public class CreditCardPayment : IPaymentStrategy
    {
        public string Pay(decimal amount)
        {
            return $"Paid ₹{amount} using Credit Card";
        }
    }

    public class UpiPayment : IPaymentStrategy
    {
        public string Pay(decimal amount)
        {
            return $"Paid ₹{amount} using UPI";
        }
    }

    public class WalletPayment : IPaymentStrategy
    {
        public string Pay(decimal amount)
        {
            return $"Paid ₹{amount} using Wallet";
        }
    }
}