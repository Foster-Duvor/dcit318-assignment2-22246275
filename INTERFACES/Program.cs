interface IMovable
{
    void Move();
}

class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("\nCar is moving.");
    }
}

class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("\nBicycle is moving.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car();
        Bicycle bicycle = new Bicycle();

        while (true)
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("            INTERFACES");
            Console.WriteLine("=================================\n");

            Console.WriteLine("Choose a vehicle:");
            Console.WriteLine("1. Car");
            Console.WriteLine("2. Bicycle");
            Console.WriteLine("3. Move both vehicles");
            Console.WriteLine("4. Quit");

            Console.Write("\nEnter your choice: ");
            string choice = Console.ReadLine()!;

            switch (choice)
            {
                case "1":
                    car.Move();
                    break;

                case "2":
                    bicycle.Move();
                    break;

                case "3":
                    Console.WriteLine();
                    car.Move();
                    bicycle.Move();
                    break;

                case "4":
                    Console.WriteLine("\nThank you for using the Interfaces application.");
                    return;

                default:
                    Console.WriteLine("\nInvalid choice. Please select 1, 2, 3, or 4.");
                    break;
            }

            Console.Write("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}