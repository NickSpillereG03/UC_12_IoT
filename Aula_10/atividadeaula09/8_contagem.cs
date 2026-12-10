int n;
Console.WriteLine("Digite um número para iniciar a contagem regressiva: ");
n = int.Parse(Console.ReadLine());

for (int i = n; i >= 1; i--)
{
    Console.WriteLine(i);
}
Console.WriteLine("Fogo!");
