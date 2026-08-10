namespace Whiteboard.TotalArea
{
    internal static class ShapeUtility
    {
        internal static double GetTotalArea(List<Shape> shapes)
        {
            double totalArea = 0;

            foreach (Shape shape in shapes)
            {
                totalArea += shape.GetArea();
            }

            return Math.Round(totalArea, 2);
        }
    }
}