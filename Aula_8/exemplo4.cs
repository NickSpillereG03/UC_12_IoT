double a, b, c, delta, x1, x2, deltaC;

Console.WriteLine("Digite os valores de a, b e c separados por enter: ");
a=double.Parse(Console.ReadLine());
if (a==0)
{
    Console.WriteLine("O valor de a não pode ser 0.");
    return;
}
b=double.Parse(Console.ReadLine());
c=double.Parse(Console.ReadLine());
delta=(b*b)-4*a*c;
Console.WriteLine($"Seu delta é {delta}.");

if (delta <0)
{
    deltaC= Math.Sqrt(-delta);
    Console.WriteLine($"As raízes para {a}, {b} e {c} são x1 = {-b}+{(deltaC)/(2*a)} e x2 = {-b}-{(deltaC)/(2*a)}.");
}

else
{
    x1=(-b+Math.Sqrt(delta))/(2*a);
    x2=(-b-Math.Sqrt(delta))/(2*a);

    Console.WriteLine($"As raízes para {a}, {b} e {c} são {x1} e {x2}.");
}

