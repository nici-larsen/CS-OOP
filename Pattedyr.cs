public abstract class Animal
{
    public abstract string Sound();
}

public class Cat : Animal
{
    public override string Sound()
    {
        return "meow fuck out the way";
    }
}

public class MaineCoon : Cat
{
    
}

public class EgyptianMau : Cat
{
    
}

public class Dog : Animal
{
    public override string Sound()
    {
        return "ning ning ning ning ninig ningning";
    }
}

public class Collie : Dog
{
    
}

public class Labrador : Dog
{
    
}
class Program
{
    static void Main()
    {
        List<Animal> animals = [new MaineCoon(), new EgyptianMau(), new Collie(), new Labrador()];

        foreach(Animal i in animals)
        {
            Console.WriteLine(i.Sound());
        }
    }
}