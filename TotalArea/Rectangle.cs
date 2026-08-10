namespace Whiteboard.TotalArea
{
    internal class Rectangle(double width, double height) : Shape
    {
        public double Width = width;
        public double Height = height;

        public override double GetArea()
        {
            return Width * Height;
        }
    }
}