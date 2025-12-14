Console.WriteLine("Введите значение диаметра: ");
double v = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите значение основания: ");
double r = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите значение высоты: ");
double h = double.Parse(Console.ReadLine()!);
Cilinder cir = new Cilinder(v, r, h);
cir.Print();
class Cilinder
{
    private double v;
    private double r;
    private double h;
    public Cilinder(double v, double r, double h)
    {
        this.v = v;
        this.r = r;
        this.h = h;
    }
    public double getv() { return v; }
    public double getr() { return r; }
    public double geth() { return h; }
    public double getArea()
    { 
        return Math.PI*r*r*h;
    }
    public double getOreo()
    {
        return (Math.PI*(Math.Pow(r, 2) / 2)) * h;
    }
    public void Print()
    {
        Console.WriteLine($"Объем Цилиндра по основной формуле:{getArea()}");
        Console.WriteLine($"Объем Цилиндра по формуле через диаметр:{getOreo()}");
    }
}