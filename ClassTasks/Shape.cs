static class Shape
{
    public static double CalculateCircleArea(double radius)
    {
        return Math.PI * Math.Pow(radius, 2);
    }

    public static double CalculateCirclePerimeter(double radius)
    {
        return 2 * Math.PI * radius;
    }

    public static double CalculateRectanglePerimeter(double length, double width)
    {
        return 2 * (length * width);
    }

    public static double CalcTrianglePerimeter(double side1, double side2, double side3)
    {
        return side1 + side2 + side3;
    }
}