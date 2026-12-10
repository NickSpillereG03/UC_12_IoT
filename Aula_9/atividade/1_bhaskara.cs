using System.Numerics;

double a, b, c, delta;
Complex raizDelta, x1, x2;
 
Console.WriteLine("Digite as constantes a, b e c, separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());
 
if (a == 0)
{
    Console.WriteLine("O valor de A não pode ser 0.");
    return;
}

b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());

delta = (b*b) - 4*a*c;

Console.WriteLine($"O valor de Delta é: {delta}");

raizDelta = Complex.Sqrt(delta);
x1 = (-b + raizDelta) / (2 * a);
x2 = (-b - raizDelta) / (2 * a);

if (delta >=0)
{
    Console.WriteLine("As raízes para {a}, {b} e {c} sã0 {x1.Real} e {x2.Real}.");
    return;
} else
{
    Console.WriteLine("Você possui duas raízes complexas.");
    Console.WriteLine("As raízes para {a}, {b} e {c} são: ");
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    Console.WriteLine($"x2 = {x2.Real} + {x2.Imaginary}i");
}