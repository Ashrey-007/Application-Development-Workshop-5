namespace Task_2;

public class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }

    public Motorcycle(string brand, double speed, bool hasCarrier)
        : base(brand, speed)
    {
        HasCarrier = hasCarrier;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Carrier: {HasCarrier}");
    }
}
