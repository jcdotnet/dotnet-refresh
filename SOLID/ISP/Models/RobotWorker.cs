using ISP.Interfaces;

namespace ISP.Models;

public class RobotWorker : IWorkable
{
    public void Work()
    {
        Console.WriteLine("Robot working");
    }
}
