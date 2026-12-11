int meta, deposito, mes;

Console.WriteLine("Digite a meta: ");
meta = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o valor que será depositado todo mês: ");
deposito = int.Parse(Console.ReadLine());

mes = 0;

while (meta > 0)
{
    meta -= deposito;
    mes++;
    Console.WriteLine($"Mês {mes} = {deposito * mes}");
}

Console.WriteLine($"Serão necessários {mes} meses para atingir a meta, tendo no total {deposito * mes}");