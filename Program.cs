using pr3.Deliveries;
using pr3.Discounts;
using pr3.Models;
using pr3.Notifications;
using pr3.Payments;

class Program
{
    static void Main()
{
    Order order = new Order();

    order.AddItem(new OrderItem("CD", 1, 2500));
    order.AddItem(new OrderItem("Headphones", 2, 7000));
    order.AddItem(new OrderItem("Poster", 3, 800));
    order.AddItem(new OrderItem("Stickers", 4, 520));

        order.Payment = new CreditCardPayment();
    order.Delivery = new CourierDelivery();

    DiscountCalculator discountCalculator = new DiscountCalculator();
    discountCalculator.AddRule(new PercentageDiscount(10));

    double total = order.GetTotalPrice();
    double finalPrice = discountCalculator.Calculate(total);

    order.Payment.ProcessPayment(finalPrice);
    order.Delivery.DeliverOrder(order);

    INotification notification = new EmailNotification();
    notification.SendNotification($"Заказ оформлен. Итоговая сумма: {finalPrice} тг");

}
}

