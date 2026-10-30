namespace ISP.Original;

public class RobotWorker : IWorker
{
    public void Eat()
    {
        Console.WriteLine("Robot eating :O");
    }

    public void Work()
    {
        Console.WriteLine("Robot working");
    }
}
