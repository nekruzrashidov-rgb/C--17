using System.Security.Cryptography;

namespace Main;

public class Rectangle : Shape
{
    public double length { get; set; }
    public double width { get; set; }
    public Rectangle(string color, double length, double width) : base(color)
    {
        this.length = length;
        this.width = width;        
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Rectangle {length} × {width} = {length * width}");
    }
}
