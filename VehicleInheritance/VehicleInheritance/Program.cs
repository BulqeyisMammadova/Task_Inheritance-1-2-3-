using VehicleInheritance.Class;

namespace VehicleInheritance;

internal class Program
{
    static void Main(string[] args)
    {
        Car car = new(2023,"Black", "Tesla", "Model S", 100, 0.2, 80);
        car.ShowInfo();
        car.Drive(100);

    }
}
