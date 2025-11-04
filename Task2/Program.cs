
//Task 2

class Circle
{
    const double PI = 3.14; //constant variable for Pi
    public double getArea(double radius)
    {
        return PI * radius * radius; //calculating area of circle
    }

    public double getPerimeter(double radius)
    {
        return 2 * PI * radius; //calculating perimeter of circle
    }
 public class Program
    {
        static void Main()
        {
            // Try to modify the constant
            // Circle.PI = 3.14159;  // This line will cause a compilation error

            // We cannot assign a new value to a constant because 'PI' is declared as const.
            // Constants are fixed values that cannot be changed once assigned.

            Circle c = new Circle();
            double radius = 5;

          
        double area = c.getArea(radius);
        double perimeter = c.getPerimeter(radius);

        Console.WriteLine("Area of circle: " + area);
        Console.WriteLine("Perimeter of circle: " + perimeter);

            
        }
        
    }
}

