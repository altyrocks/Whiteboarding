using Whiteboard.TotalArea;

namespace Whiteboard.Tests;

public class TotalAreaTests
{
    [Fact]
    public void Circle_Area() => Assert.Equal(Math.PI * 25, new Circle(5).GetArea(), 10);

    [Fact]
    public void Square_Area() => Assert.Equal(16, new Square(4).GetArea());

    [Fact]
    public void Rectangle_Area() => Assert.Equal(18, new Rectangle(3, 6).GetArea());

    [Fact]
    public void GetTotalArea_SumsAndRoundsToTwoPlaces() =>
        Assert.Equal(112.54, ShapeUtility.GetTotalArea([new Circle(5), new Square(4), new Rectangle(3, 6)]));

    [Fact]
    public void GetTotalArea_EmptyList_ReturnsZero() =>
        Assert.Equal(0, ShapeUtility.GetTotalArea([]));
}
