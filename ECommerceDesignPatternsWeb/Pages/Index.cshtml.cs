using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommerceDesignPatternsWeb.Factories;
using ECommerceDesignPatternsWeb.Models;
using ECommerceDesignPatternsWeb.Discounts;
using ECommerceDesignPatternsWeb.Payments;
using ECommerceDesignPatternsWeb.Orders;
using ECommerceDesignPatternsWeb.Notifications;

namespace ECommerceDesignPatternsWeb.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string ProductType { get; set; }

        [BindProperty]
        public string ProductName { get; set; }

        [BindProperty]
        public decimal Price { get; set; }

        [BindProperty]
        public int Quantity { get; set; }

        [BindProperty]
        public string DiscountType { get; set; }

        [BindProperty]
        public string PaymentMethod { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string ProductDetails { get; set; }
        public string PaymentMessage { get; set; }
        public List<string> Notifications { get; set; } = new List<string>();
        public bool OrderPlaced { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            ProductFactory factory = new ProductFactory();

            Product product = factory.CreateProduct(ProductType, ProductName, Price);

            TotalAmount = Price * Quantity;

            IDiscount discount = new NoDiscount();

            if (DiscountType == "seasonal")
            {
                discount = new SeasonalDiscount(discount);
            }
            else if (DiscountType == "both")
            {
                discount = new CouponDiscount(new SeasonalDiscount(discount));
            }

            FinalAmount = discount.ApplyDiscount(TotalAmount);

            Order order = new OrderBuilder()
                .SetProduct(product)
                .SetQuantity(Quantity)
                .SetFinalAmount(FinalAmount)
                .Build();

            ProductDetails = order.Product.GetProductDetails();

            IPaymentStrategy payment;

            if (PaymentMethod == "credit")
            {
                payment = new CreditCardPayment();
            }
            else if (PaymentMethod == "upi")
            {
                payment = new UpiPayment();
            }
            else
            {
                payment = new WalletPayment();
            }

            PaymentMessage = payment.Pay(FinalAmount);

            NotificationService notificationService = new NotificationService();
            notificationService.Subscribe(new EmailNotification());
            notificationService.Subscribe(new SmsNotification());

            Notifications = notificationService.Notify("Your order has been placed successfully!");

            OrderPlaced = true;
        }
    }
}