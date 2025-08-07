using System;

namespace AbstractClassApp
{
  // Abstract class Shape
  public abstract class Shape
  {
    public abstract double GetArea();
  }

  // Derived class Circle
  public class Circle : Shape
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

    public double Radius
    {
      get { return radius; }
    }
  }

  // Derived class Rectangle
  public class Rectangle : Shape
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

    public double Length
    {
      get { return length; }
    }

    public double Width
    {
      get { return width; }
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("=== Abstract Classes and Methods Demo ===");
      Console.WriteLine();

      // Create instances of Circle and Rectangle
      Circle circle = new Circle(5.0);
      Rectangle rectangle = new Rectangle(4.0, 6.0);

      // Display their areas
      Console.WriteLine($"Circle with radius {circle.Radius}:");
      Console.WriteLine($"Area = {circle.GetArea():F2}");
      Console.WriteLine();

      Console.WriteLine($"Rectangle with length {rectangle.Length} and width {rectangle.Width}:");
      Console.WriteLine($"Area = {rectangle.GetArea():F2}");
      Console.WriteLine();

      Console.WriteLine("Press any key to exit...");
      Console.ReadKey();
    }
  }
}
