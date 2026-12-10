int palpite, n = 0;

Console.WriteLine("Digite um número entre 1 e 10: ");
palpite = int.Parse(Console.ReadLine());

do
{
    Console.WriteLine("Errou, tente de novo: ");
    n = n + 1;
    palpite = int.Parse(Console.ReadLine());
} while (palpite != 7);

n = n + 1;
Console.WriteLine($"Número correto! Você acertou em {n} tentativas!");