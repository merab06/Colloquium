using Colloquium;

internal class Program
{
    private static void Main(string[] args)
    {
        Student studA = new Student();
        Student studB = new Student();
        Student studBagaev = new Student("Багаев Аслан", 4, 4);
        Student studAbaev = new Student("Абаев Георгий", 7, 3.4);
        Student studAtaev = new Student("Атаев Сослан", 5, 3);

        School school = new School("ФизМат");
        school.Add(studB);
        school.Add(studBagaev);
        school.Add(studAbaev);
        school.Add(studA);
        school.Add(studAtaev);
        Console.WriteLine(school);

        Console.WriteLine();

        school.Sort(x => x.Grade >= 5);

        Console.WriteLine(school);
    }
}