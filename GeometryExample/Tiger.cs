namespace GeometryExample;

using System;

public class Tiger : Animal
{
    public Tiger(string name, int weight)
    {
        SetMe(name, weight);
    }

    public override void Show()
    {
        Console.WriteLine($"Name: {name}, Weight: {weight}");
    }
}