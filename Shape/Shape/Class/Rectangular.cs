namespace Shape.Class;

internal class Rectangular:Shape
{
    public double Lenght;
    public Rectangular(string color, double lenght) : base(color)
    {
        Lenght = lenght;
        Area = lenght * lenght;
       
    }
}
