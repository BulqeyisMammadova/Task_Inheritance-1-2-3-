namespace VehicleInheritance.Class;

internal class Vehicle
{
    public string Color { get; set; }
    public int Year { get; set; }
    public Vehicle(string color, int year)
    {
        while (year < 0)
        {
            year = int.Parse(Console.ReadLine());
        }

        Year = year;
        Color = color;
    }
}
