
public class Shape
{
    private string _color;

    // Constructor
    public Shape(string color)
    {
        _color = color;
    }

    // Return the shape color
    public string GetColor()
    {
        return _color;
    }

    // Change the shape color
    public void SetColor(string color)
    {
        _color = color;
    }

    // Return the area of the shape
    public virtual double GetArea()
    {
        return 0;
    }
}

