using OnlineShoppingDB.Domain.Entities;

public class Order
{
    public int Id { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal ShippingCost { get; private set; }
    public decimal TotalToPay { get; private set; }

    public string PaymentMethod { get; private set; } = null!;
    public string DeliveryCompany { get; private set; } = null!;

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(IEnumerable<CartItem> cartItems, decimal shippingCost, string paymentMethod, string deliveryCompany)
    {
        CreatedAt = DateTime.UtcNow;
        Subtotal = cartItems.Sum(i => i.LineTotal);
        ShippingCost = shippingCost;
        TotalToPay = Subtotal + ShippingCost;

        PaymentMethod = paymentMethod;
        DeliveryCompany = deliveryCompany;

        _items.AddRange(cartItems.Select(ci =>
            new OrderItem(ci.Product.Id, ci.Product.Name, ci.Product.Price, ci.Quantity)));
    }
}