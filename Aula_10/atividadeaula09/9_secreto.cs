int palpite, n = 0;

do
{

    Console.WriteLine("Digite um número entre 1 e 10: ");
    palpite = int.Parse(Console.ReadLine());

    if (palpite != 7) {
        n = n + 1;
        Console.WriteLine("Errou, tente de novo: ");
    }
} while (palpite != 7);


Console.WriteLine($"Número correto! Você acertou em {n + 1} tentativas!");