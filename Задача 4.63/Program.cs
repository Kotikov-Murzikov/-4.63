
Console.Write("Введите длину a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину c: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину d: ");
double d = Convert.ToDouble(Console.ReadLine());

double x1;
x1 = a - 2;
double x2;
x2 = b - 2;

if (c <= x1 & d <= x2)
{
    Console.WriteLine($"Открытка поместится.");
}
else if (d <= x1 & c <= x2)
{
    Console.WriteLine($"Открытка поместится.");
}
else
{
    Console.WriteLine($"Открытка не поместится.");
}