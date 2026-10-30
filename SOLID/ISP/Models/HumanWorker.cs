using ISP.Interfaces;
namespace ISP.Models;

public class HumanWorker : IEatable, IWorkable {
    public void Eat()
    {
        Console.WriteLine("Human worker eating");
    }

    public void Work()
    {
        Console.WriteLine("Human worker working");
    }
}
