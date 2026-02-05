public class Order : IPrototype<Order>
{
    public int OrderNumber { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalPrice { get; set; }

    public Address DeliveryAddress { get; set; }

    // ГЛУБОКОЕ копирование
    public Order Clone()
    {
        Order copy = (Order)this.MemberwiseClone();

        if (DeliveryAddress != null)
        {
            copy.DeliveryAddress = DeliveryAddress.Clone();
        }

        return copy;
    }

    public override string ToString()
    {
        return $"Order #{OrderNumber}, Customer: {CustomerName}, " +
               $"Price: {TotalPrice}, Address: {DeliveryAddress}";
    }
}
