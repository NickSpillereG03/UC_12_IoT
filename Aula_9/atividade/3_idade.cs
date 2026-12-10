string nome;
int nasc;

Console.WriteLine("Qual o seu nome? ");
nome = Console.ReadLine();
Console.WriteLine("Quando você nasceu? ");
nasc = int.Parse(Console.ReadLine());

for (int i = nasc; i <= 2026; i++)
{
    Console.WriteLine($"Em 2026 você terá {2026 - nasc} anos");
    return;
}

