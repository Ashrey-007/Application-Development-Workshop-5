namespace Task_4;

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started using push button.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}
