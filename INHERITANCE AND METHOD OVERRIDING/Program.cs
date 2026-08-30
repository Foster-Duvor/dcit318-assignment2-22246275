class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Some generic sound");
    }
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Bark");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Meow");
    }
}

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine(" INHERITANCE AND METHOD OVERRIDING");
            Console.WriteLine("=================================\n");

            Animal animal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            Console.WriteLine("Animal sound:");
            animal.MakeSound();

            Console.WriteLine("\nDog sound:");
            dog.MakeSound();

            Console.WriteLine("\nCat sound:");
            cat.MakeSound();

            Console.WriteLine("\n---------------------------------");
            Console.Write("Do you want to quit the application? (Y/N): ");
            string choice = Console.ReadLine()!.ToUpper();

            if (choice == "Y")
            {
                Console.WriteLine("\nThank you for using the application.");
                break;
            }
        }
    }
}