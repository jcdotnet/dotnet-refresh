using Builder.Original;

namespace Builder.Refactored;

public class ComputerBuilder
{
    private readonly Computer _computer = new Computer();
    public ComputerBuilder SetCPU(string cpu)
    {
        _computer.CPU = cpu;
        return this;
    }
    public ComputerBuilder SetRAM(int ram)
    {
        _computer.RAM = ram;
        return this;
    }
    public ComputerBuilder SetStorage(int storage)
    {
        _computer.Storage = storage;
        return this;
    }
    public ComputerBuilder SetGPU(string gpu)
    {
        _computer.GPU = gpu;
        return this;
    }

    public Computer Build()
    {
        return _computer;
    }
}
