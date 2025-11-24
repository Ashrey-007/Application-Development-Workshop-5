using System;
using Task_3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Teacher Demonstration ===");

        NepaliTeacher nepali = new NepaliTeacher("Ram");
        EnglishTeacher english = new EnglishTeacher("Sita");

        nepali.Teaching();
        nepali.SalaryInfo();

        english.Teaching();
        english.SalaryInfo();

        Console.WriteLine("\n=== Printer Demonstration ===");

        Printer printer = new Printer();

        printer.Print("Hello Students!");
        printer.Print(2025);
        printer.Print("This is repeated", 3);
    }
}