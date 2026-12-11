// esta é a número 4 + o desafio.
using System.Numerics;

int menu, n;
double t, f, n1, n2, a, b, c, delta;
Complex raizDelta, x1, x2;

do
{

    Console.WriteLine("Escolha uma das opções abaixo:");
    Console.WriteLine("1 - Converter Celsius para Fahrenheit");
    Console.WriteLine("2 - Tabuada");
    Console.WriteLine("3 - Maior entre Dois números");
    Console.WriteLine("4 - Bhaskara");
    Console.WriteLine("0 - Sair");
    menu = int.Parse(Console.ReadLine());

    switch (menu)
    {

        case 1:
            {
                Console.WriteLine("Digite sua temperatura em Celsius: ");
                t = double.Parse(Console.ReadLine());

                f = t * 1.8 + 32;

                Console.WriteLine($"Sua temperatura em Fahrenheit é {f}F.");
                break;
            };

        case 2:
            {
                Console.Write("Tabuada de qual número? ");
                n = int.Parse(Console.ReadLine());

                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{n} x {i} = {n * i}");
                };
                break;
            };

        case 3:
            {
                Console.WriteLine("Digite o primeiro número: ");
                n1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Agora, digite o segundo número: ");
                n2 = double.Parse(Console.ReadLine());

                if (n1 > n2)
                {
                    Console.WriteLine($"O número {n1} é maior que {n2}.");
                } else if(n1 < n2)
                {
                    Console.WriteLine($"O número {n1} é menor que {n2}.");
                } else
                {
                    Console.WriteLine("Os dois números são iguais");
                };
                break;
            };

            case 4:
            {
                    Console.WriteLine("Digite as constantes a, b e c, " +
                  "separadas pela tecla ENTER: ");
                  a = double.Parse(Console.ReadLine());
 

                    if (a == 0)
                {
                    Console.WriteLine("Uma equacao quadratica " +
                        "necessita que o valor de a " +
                        "seja diferente de 0");

                    break;
                }


                b = double.Parse(Console.ReadLine());
                c = double.Parse(Console.ReadLine());


                delta = (b * b) - 4 * a * c;

                Console.WriteLine($"O valor de delta é: {delta}");
 

                raizDelta = Complex.Sqrt(delta);

                x1 = (-b + raizDelta) / (2 * a);
                x2 = (-b - raizDelta) / (2 * a);


                if (delta >= 0)
                {
                    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
                       $"sao {x1.Real} e {x2.Real}.");
                }


                else
                {
                    Console.WriteLine("Voce tem duas raizes complexas");
 
                    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
                    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
                    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
                }
                break;
            };
        default:
            {
                Console.WriteLine("Opção inválida");
                break;
            };
        
    };
    
} while (menu != 0);

Console.WriteLine("Até logo!");