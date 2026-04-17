namespace GeometryExample;

using System;

public class Animal
{
    protected string name;
    protected int weight;

    public void SetMe(string name, int weight)
    {
        this.name = name;
        this.weight = weight;
    }

    public virtual void Show()
    {
        Console.WriteLine($"Name: {name}, Weight: {weight}");
    }
}