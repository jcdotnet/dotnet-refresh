namespace LSP.Models;

public class Square : Shape
{
    public double Sides { get; set; }

    public override double GetArea() => Sides * Sides;
}
