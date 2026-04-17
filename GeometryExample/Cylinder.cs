namespace GeometryExample;

using System;

public class Cylinder
{
    public double r, h;
    public double baseA, lateralA, totalA, volume;
    
    public void Process()
    {
        
        Console.WriteLine("Enter the dimensions of the cylinder"); 
        
        Console.Write("Radius: "); 
        r = double.Parse(Console.ReadLine());

        Console.Write("Height: "); 
        h = double.Parse(Console.ReadLine());

        baseA = r * r * Math.PI;
        lateralA = 2 * Math.PI * r * h;
        totalA = 2 * Math.PI * r * (h + r);
        volume = Math.PI * r * r * h;
    }
    
    public void Result()
    {
        Console.WriteLine("\nCylinder Characteristics:");
        Console.WriteLine($"Radius: {r}, Height: {h}");
        Console.WriteLine($"Base: {baseA:F2} | Lateral: {lateralA:F2} | Total: {totalA:F2} | Volume: {volume:F2}");
    }
}