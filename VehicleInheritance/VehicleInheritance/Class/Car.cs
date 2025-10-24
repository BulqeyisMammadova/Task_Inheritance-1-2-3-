namespace VehicleInheritance.Class;

internal class Car:Vehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public double FuelCapacity { get; set; }
    public double FuelFor1Km { get; set; }
    public double CurrentFuel { get; set; }


    public Car(int year, string color, string brand, string model, double fuelCap, double fuelFor, double currentFuel):base(color,year )
    {
        Brand = brand;
        Model = model;
        FuelCapacity = fuelCap;
        FuelFor1Km = fuelFor;
        CurrentFuel = currentFuel;
        
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Brand:{Brand},Model:{Model},FuelCapacity:{FuelCapacity},FuelFor1Km:{FuelFor1Km},CurrentFuel:{CurrentFuel}, Year:{Year}, Color:{Color}");
    }

    public void Drive(double km)
    {
        double carFuelForKm = km * FuelFor1Km;
        if (carFuelForKm <= CurrentFuel) 
        {
            CurrentFuel -= carFuelForKm;
            Console.WriteLine($"CuCurrentFuel:{CurrentFuel}");
        }
        else
        {
            Console.WriteLine("there was no petrol");
        }
    }
}
