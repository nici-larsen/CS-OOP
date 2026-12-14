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

public class Dog : Animal
{
    public override string Sound()
    {
        return "ning ning ning ning ninig ningning";
    }
}

class Program
{
    static void Main()
    {
        List<Animal> animals = [new Cat(), new Dog()];

        foreach(Animal i in animals)
        {
            Console.WriteLine(i.Sound());
        }
        
    }
}