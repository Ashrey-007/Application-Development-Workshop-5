namespace Task_3;

public class EnglishTeacher : Teacher
{
    public EnglishTeacher(string name) : base(name) { }
    // Teaching() is NOT overridden → uses base class method
}
