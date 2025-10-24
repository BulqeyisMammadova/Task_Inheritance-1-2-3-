using PersonInheritance.Class;

namespace PersonInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person[] people = new Person[5];
            {
                people[0] = new("Murad");
                people[1] = new("Leyla", "Memmedova");
                people[2] = new("Nezrin", "Abbasova", 19);
                people[3] = new("Ali", "Nag", 24);
                people[4] = new("Aysu", "Veliyeva");
                
            }
            foreach(var person in people)
            {
                person.PrintInfo();
            }
        }
    }
}
