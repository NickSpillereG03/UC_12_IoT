int n;
double soma = 0, media;

Console.WriteLine("Digite a quantidade de notas: ");
n = int.Parse(Console.ReadLine());

for (int i = 1; i <= n; i++)
{
    Console.WriteLine($"Digite a nota {i}: ");
    double nota = double.Parse(Console.ReadLine());
    soma += nota;
}

media = soma / n;

Console.WriteLine($"A média das notas é {media}.");

if (media >= 7)
{
    Console.WriteLine("Parabéns! Você foi aprovado.");
}
else
{
    Console.WriteLine("Infelizmente, você foi reprovado.");
}