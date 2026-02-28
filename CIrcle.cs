namespace Main;

public class CIrcle : Shape
{
    public double radius { get; set; }
    public CIrcle(string color, double radius) : base(color)
    {
        this.radius = radius;
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Circle = {3.14 * (radius * radius)}");
    }
}
