using System;
public class TPTriangle
{
    private double a;
    private double b;

    public TPTriangle()
    {
        a = 0;
        b = 0;
    }

    public TPTriangle(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public TPTriangle(TPTriangle other)
    {
        this.a = other.a;
        this.b = other.b;
    }

    public void Input()
    {
        Console.Write("Введіть катет a: ");
        a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введіть катет b: ");
        b = Convert.ToDouble(Console.ReadLine());
    }

    public void Print()
    {
        Console.WriteLine($"Катет a = {a}, Катет b = {b}");
        Console.WriteLine($"Площа = {Area():F2}");
        Console.WriteLine($"Периметр = {Perimeter():F2}");
    }

    public double Area()
    {
        return (a * b) / 2;
    }

    public double Perimeter()
    {
        double c = Math.Sqrt(a * a + b * b);
        return a + b + c;
    }

    public bool IsEqualArea(TPTriangle other)
    {
        return Math.Abs(this.Area() - other.Area()) < 0.0001;
    }

    public static TPTriangle operator +(TPTriangle t1, TPTriangle t2)
    {
        return new TPTriangle(t1.a + t2.a, t1.b + t2.b);
    }

    public static TPTriangle operator -(TPTriangle t1, TPTriangle t2)
    {
        return new TPTriangle(t1.a - t2.a, t1.b - t2.b);
    }

    public static TPTriangle operator *(TPTriangle t, double number)
    {
        return new TPTriangle(t.a * number, t.b * number);
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Введення даних для трикутника t1:");
        TPTriangle t1 = new TPTriangle();
        t1.Input();

        Console.WriteLine("\nСтворення трикутника t2 (3, 4):");
        TPTriangle t2 = new TPTriangle(3, 4);

        Console.WriteLine("\nТрикутник t1:");
        t1.Print();

        Console.WriteLine("\nТрикутник t2:");
        t2.Print();

        Console.WriteLine("\nПорівняння площ:");
        Console.WriteLine(t1.IsEqualArea(t2)
            ? "Трикутники мають однакову площу."
            : "Трикутники мають різну площу.");

        Console.WriteLine("\nОперація t1 + t2:");
        TPTriangle sum = t1 + t2;
        sum.Print();

        Console.WriteLine("\nОперація t1 - t2:");
        TPTriangle diff = t1 - t2;
        diff.Print();

        Console.WriteLine("\nОперація t1 * 2:");
        TPTriangle scaled = t1 * 2;
        scaled.Print();
    }
}
