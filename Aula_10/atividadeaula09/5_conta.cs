double conta, total, valorguy, dez;
int pessoa;

Console.WriteLine("Digite o valor da conta: ");
conta = double.Parse(Console.ReadLine());
Console.WriteLine("Agora, digite o número de pessoas: ");
pessoa = int.Parse(Console.ReadLine());

dez = (conta / 100) * 10;
valorguy = (conta + dez) / pessoa;
total = conta + dez;

Console.WriteLine($"O total da conta com 10% de serviço é de {total}.");
Console.WriteLine($"O valor que cada pessoa deve pagar é de {valorguy}.");