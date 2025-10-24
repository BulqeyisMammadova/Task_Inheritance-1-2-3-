namespace PersonInheritance.Class;

internal class Person
{
    public string Name { get; set; }
    public string SurName { get; set; }
    public byte Age { get; set; }

    public Person(string name)
    {
        Name = name;
        SurName = "XXXXXXXX";
        Age = 0;
    }
    public Person(string name, string surName) : this(name)
    {

        if (surName.Length > 3)
        {
            SurName = surName;
        }
        else
        {
            SurName = "XXXXXXX";
        }
        Age = 0;
    }
    public Person(string name, string surName, byte age) : this(name, surName)
    {
        Age = age;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Name:{Name}, SurName:{SurName}, Age:{Age}");
    }
}
