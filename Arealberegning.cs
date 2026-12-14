public abstract class Shapes
{
    public abstract double GetArea();
  
}
public class Cirkel : Shapes
{
    double radius;
    public Cirkel(double shapeRadius)
    {
        radius = shapeRadius;
    }
    public override double GetArea()
    {
        return radius * radius * 3.14;
        
    }
}

public class Rektangel : Shapes
{
    double height;
    double length;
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

public class Trekant : Shapes
{
    double a;
    double b;
    double c;
    
    public Trekant(double shapea, double shapeb)
    {
        a = shapea;
        b = shapeb;
        c = Math.Sqrt(a*a+b*b);
        
    }

    public override double GetArea()
    {
        double s = 2/(a+b+c);
        return Math.Sqrt(s-(s-a)*(s-b)*(s-c));
    }
}

class Program
{
    static void Main()
    {
        List<Shapes> shapes = [new Cirkel(10), new Rektangel(10,10), new Trekant(10,10)]; 

        foreach (Shapes i in shapes)
        {
            Console.WriteLine(i.GetArea());
        }
    }
}