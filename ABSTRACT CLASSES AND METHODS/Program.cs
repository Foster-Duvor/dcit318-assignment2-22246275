abstract class Shape
{
    public abstract double GetArea();
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    private double length;
    private double width;

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
    }

    public override double GetArea()
    {
        return length * width;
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
            Console.WriteLine("     ABSTRACT CLASSES AND METHODS");
            Console.WriteLine("=================================\n");

            // Get circle radius
            Console.Write("Enter the radius of the circle: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            // Get rectangle dimensions
            Console.Write("\nEnter the length of the rectangle: ");
            double length = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the width of the rectangle: ");
            double width = Convert.ToDouble(Console.ReadLine());

            // Create objects
            Circle circle = new Circle(radius);
            Rectangle rectangle = new Rectangle(length, width);

            // Display results
            Console.WriteLine("\n----------- AREA DETAILS -----------");
            Console.WriteLine($"Circle Radius: {radius}");
            Console.WriteLine($"Circle Area: {circle.GetArea():F2}");

            Console.WriteLine();

            Console.WriteLine($"Rectangle Length: {length}");
            Console.WriteLine($"Rectangle Width: {width}");
            Console.WriteLine($"Rectangle Area: {rectangle.GetArea():F2}");
            Console.WriteLine("------------------------------------");

            // Ask whether to continue
            Console.Write("\nDo you want to calculate another area? (Y/N): ");
            string choice = Console.ReadLine()!.ToUpper();

            if (choice == "N")
            {
                Console.WriteLine("\nThank you for using the application.");
                break;
            }
        }
    }
}