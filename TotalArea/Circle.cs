namespace Whiteboard.TotalArea
{
    internal class Circle(double radius) : Shape
    {
        public double Radius = radius;

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}