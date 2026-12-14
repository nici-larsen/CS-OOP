public abstract class Shapes
{
    public double radius;
    public double height;
    public double length;
    
    public abstract double GetArea();
  
}
public class Cirkel : Shapes
{
    public Cirkel(double shapeRadius)
    {
        radius = shapeRadius;
    }
    public override double GetArea()
    {
        return radius * 3.14 * radius * 3.14;
        
    }
}

public class Rektangel : Shapes
{
      public Rektangel(double shapeHeight, double shapeLength)
    {
        height = shapeHeight;
        length = shapeLength;
    }

    public override double GetArea()
    {
        return height * length;
        
    }
}

class Program{
    static void Main()
    {
        Cirkel cirkel = new(10);
        Rektangel rektangel = new(10,10);

        Console.WriteLine(cirkel.GetArea());
        Console.WriteLine(rektangel.GetArea());
    }
}