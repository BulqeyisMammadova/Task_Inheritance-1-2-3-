namespace Shape.Class;

internal class Circle:Shape
{
    public double Radius;
    public Circle(string color, double radius) : base(color)
    {
        Radius = radius;
        Area = (radius * radius) * Math.PI;
        
    }
}
