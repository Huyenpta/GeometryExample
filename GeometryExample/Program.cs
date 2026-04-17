using System;

namespace GeometryExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Bài 1
            Cylinder c = new Cylinder();
            c.Process();
            c.Result();

            Console.WriteLine("\n--- Exercise 2 ---");

            // Bài 2
            Tiger t = new Tiger("tiger", 100);
            Lion l = new Lion("lion", 200);

            t.Show();
            l.Show();

            Console.ReadLine();
        }
    }
}