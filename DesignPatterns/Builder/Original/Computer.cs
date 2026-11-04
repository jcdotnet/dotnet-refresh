namespace Builder.Original;

public class Computer
{
    public string? CPU { get; set; }
    public int RAM { get; set; }
    public int Storage { get; set; }
    public string? GPU { get; set; }

    public override string ToString()
    {
        return $"CPU: {CPU}, RAM: {RAM} Gb, Storage: {Storage} Gb, GPU: {GPU}";
    }
}
