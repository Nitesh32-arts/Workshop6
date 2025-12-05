public class Rectangle
{
    private double length;   // field to store length
    private double breadth;  // field to store breadth

    // expression-bodied property for Length
    public double Length
    {
        get => length;       // returns length
        set => length = value; // sets length
    }

    // expression-bodied property for Breadth
    public double Breadth
    {
        get => breadth;        // returns breadth
        set => breadth = value; // sets breadth
    }

    // expression-bodied method to calculate area
    public double GetArea() => length * breadth;

    // expression-bodied method to calculate perimeter
    public double GetPerimeter() => 2 * (length + breadth);

    // expression-bodied method to show details
    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
}
