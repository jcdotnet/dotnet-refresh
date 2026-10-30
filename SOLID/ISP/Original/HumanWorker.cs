namespace ISP.Original;

public class HumanWorker : IWorker
{
    public void Eat()
    {
        Console.WriteLine("Human worker eating");
    }

    public void Work()
    {
        Console.WriteLine("Human worker working");
    }
}
