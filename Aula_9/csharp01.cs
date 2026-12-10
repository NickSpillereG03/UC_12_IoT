// Inclusão da Biblioteca
using System.Numerics;

// Declaração das variáveis (raiz e complexa) 
double a, b, c, delta;
Complex raizDelta, x1, x2;
 
// Pede para escrever os valor de A primeiro e lê
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());
 
// Quando a = 0, ele não roda
if (a == 0)
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    // Encerra o programa
    return;
}

// Lê os valores de b e c
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());

// Fórmula de Delta
delta = (b * b) - 4 * a * c;

Console.WriteLine($"O valor de delta é: {delta}");
 
// Uma conta só, para qualquer delta
raizDelta = Complex.Sqrt(delta);
// Calcula X1 e X2
x1 = (-b + raizDelta) / (2 * a);
x2 = (-b - raizDelta) / (2 * a);

// Mostra o resultado se o Delta é maior que 0
if (delta >= 0)
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1.Real} e {x2.Real}.");
}

// Se o Delta for menor que 0, ele mostra as raízes complexas
else
{
    Console.WriteLine("Voce tem duas raizes complexas");
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}