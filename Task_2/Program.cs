using System;
using Task_2;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car("Toyota", 120, 5);
        Motorcycle bike = new Motorcycle("Yamaha", 90, true);

        Console.WriteLine("=== Car Details ===");
        car.Start();
        car.DisplayInfo();
        car.Stop();
        Console.WriteLine();

        Console.WriteLine("=== Motorcycle Details ===");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
        Console.WriteLine();
    }
}