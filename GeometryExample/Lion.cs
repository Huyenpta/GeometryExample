namespace GeometryExample;

using System;

public class Lion : Animal
{
    public Lion(string name, int weight)
    {
        SetMe(name, weight);
    }

    public override void Show()
    {
        Console.WriteLine($"Name: {name}, Weight: {weight}");
    }
}