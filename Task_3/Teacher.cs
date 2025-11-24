namespace Task_3;

public class Teacher
{
    public string Name { get; set; }

    public Teacher(string name)
    {
        Name = name;
    }

    public virtual void Teaching()
    {
        Console.WriteLine($"{Name} teaches in English");
    }

    public void SalaryInfo()   // non-overridable because NOT virtual
    {
        Console.WriteLine($"{Name}'s salary info cannot be overridden.");
    }
}
