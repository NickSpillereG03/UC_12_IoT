string nome;
int idade;

Console.WriteLine("Digite o seu nome e sua idade apertando enter: ");
nome=Console.ReadLine();
idade=int.Parse(Console.ReadLine());

// Console.WriteLine("Olá, " + nome + "! Você tem " + idade + " anos.");

Console.WriteLine($"Olá, {nome}! Você tem {idade} anos.");