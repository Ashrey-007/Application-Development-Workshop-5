namespace Task_3;

public class NepaliTeacher : Teacher
{
    public NepaliTeacher(string name) : base(name) { }

    public override void Teaching()
    {
        Console.WriteLine($"{Name} teaches in Nepali");
    }
}
