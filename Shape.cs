namespace Main;

public class Shape
{
    public string Color { get; set; } = string.Empty;
    public Shape(string color)
    {
        Color = color;
    }
    public void ShowColor()
    {
        System.Console.WriteLine($"The color is  -  {Color}");
    }
}
