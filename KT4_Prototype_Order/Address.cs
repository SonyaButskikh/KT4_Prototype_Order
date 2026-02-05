public class Address
{
    public string City { get; set; }
    public string Street { get; set; }

    public Address Clone()
    {
        return new Address
        {
            City = this.City,
            Street = this.Street
        };
    }

    public override string ToString()
    {
        return $"{City}, {Street}";
    }
}
