double x, y, area, perimetro;

Console.WriteLine("Digite o valor da largura: ");
x = double.Parse(Console.ReadLine());
Console.WriteLine("Agora, digite o valor da altura: ");
y = double.Parse(Console.ReadLine());

area = x * y;
perimetro = 2 * (x + y);

Console.WriteLine($"A área do retângulo é {area}.");
Console.WriteLine($"O perímetro do retângulo é {perimetro}.");