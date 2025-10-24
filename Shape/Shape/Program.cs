using Shape.Class;

namespace Shape;

internal class Program
{
    static void Main(string[] args)
    {
        Circle circle = new("blue", 2);
        circle.GetInfo();

        Rectangular rectangular = new("yellow", 4);
        rectangular.GetInfo();
    }
}
