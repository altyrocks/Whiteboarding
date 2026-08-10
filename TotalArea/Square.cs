using Whiteboard.TotalArea;

internal class Square(double side) : Shape
{
    public double Side = side;

    public override double GetArea()
    {
        return Side * Side;
    }
}