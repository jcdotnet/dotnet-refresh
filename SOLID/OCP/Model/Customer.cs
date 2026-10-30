namespace OCP.Model;

public abstract class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public abstract decimal GetDiscountPercentage();
}
