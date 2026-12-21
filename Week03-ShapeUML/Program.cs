// Week 03 - Exercise 05 Mini-Lab: Shape UML (abstract Shape, Circle, Rectangle)
using System.Drawing;

Shape[] shapes =
{
    new Circle(new Point(0, 0), 2.5),
    new Rectangle(new Point(1, 1), 3, 4),
};

foreach (Shape s in shapes)
{
    Console.WriteLine($"{s.GetType().Name}: origin=({s.getOrigin().X},{s.getOrigin().Y}) color={s.getColor().Name} " +
                      $"area={s.area():F2} perimeter={s.perimeter():F2}");
}

// Method names follow the UML diagram exactly (getColor, setColor, ...).
public abstract class Shape
{
    private Color color;
    private Point origin;

    public abstract double area();
    public Color getColor() => color;
    public Point getOrigin() => origin;
    public abstract double perimeter();
    public void setColor(Color col) { color = col; }
    public void setOrigin(Point org) { origin = org; }
}

public class Circle : Shape
{
    private double radius;

    public Circle() { radius = 1; }
    public Circle(Point org, double rad) { setOrigin(org); radius = rad; }

    public override double area() => Math.PI * radius * radius;
    public double getRadius() => radius;
    public override double perimeter() => 2 * Math.PI * radius;
    public void setRadius(double r) { radius = r; }
}

public class Rectangle : Shape
{
    private double height;
    private double width;

    public Rectangle(Point org, double h, double w) { setOrigin(org); height = h; width = w; }

    public override double area() => height * width;
    public double getH() => height;
    public double getW() => width;
    public override double perimeter() => 2 * (height + width);
}
