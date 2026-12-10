string nome;
int nasc, idade;

Console.WriteLine("Qual o seu nome? ");
nome = Console.ReadLine();
Console.WriteLine("Quando você nasceu? ");
nasc = int.Parse(Console.ReadLine());
idade = 2026 - nasc;

for (int i = nasc; i <= 2026; i++)
{
    Console.WriteLine($"Olá {nome}, em 2026 você terá {idade} anos!");
    return;
}

