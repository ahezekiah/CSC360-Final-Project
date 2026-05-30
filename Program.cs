using System;

namespace CSC360_Final_Project
{
    // FACTORY METHOD PATTERN
    // Category: Creational Pattern
    // Purpose: Lets a factory class decide which object to create.
    // This helps because the client code does not directly create Dog or Cat using "new".

    // PRODUCT:
    // This interface defines what every animal must be able to do.
    public interface IAnimal
    {
        void Speak();
    }

    // CONCRETE PRODUCT:
    // Dog is one real object that the factory can create.
    public class Dog : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("Dog says: Woof!");
        }
    }

    // CONCRETE PRODUCT:
    // Cat is another real object that the factory can create.
    public class Cat : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("Cat says: Meow!");
        }
    }

    // CREATOR:
    // This abstract factory defines the factory method.
    // It does not decide the exact animal here.
    public abstract class AnimalFactory
    {
        public abstract IAnimal CreateAnimal();
    }

    // CONCRETE CREATOR:
    // This factory specifically creates Dogs.
    public class DogFactory : AnimalFactory
    {
        public override IAnimal CreateAnimal()
        {
            return new Dog();
        }
    }

    // CONCRETE CREATOR:
    // This factory specifically creates Cats.
    public class CatFactory : AnimalFactory
    {
        public override IAnimal CreateAnimal()
        {
            return new Cat();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Factory Method Demo");
            Console.WriteLine("-------------------");

            // The client works with the factory, not the exact class directly.
            AnimalFactory dogFactory = new DogFactory();
            IAnimal dog = dogFactory.CreateAnimal();
            dog.Speak();

            AnimalFactory catFactory = new CatFactory();
            IAnimal cat = catFactory.CreateAnimal();
            cat.Speak();

            Console.WriteLine();
            Console.WriteLine("Demo Explanation:");
            Console.WriteLine("Factory Method is creational because it controls object creation.");
            Console.WriteLine("Instead of the client creating animals directly, the factories create them.");

            Console.ReadLine();
        }
    }
}