double temp;
string op;

Console.Write("Escolha qual unidade de medida que você possui na temperatura (C, F ou K): ");
op = Console.ReadLine();
Console.WriteLine("Agora, digite a sua temperatura: ");
temp = double.Parse(Console.ReadLine());

switch (op)
{
    case "C":
        Console.WriteLine($"Temperatura em Fahrenheit: {temp * 1.8 + 32}F");
        Console.WriteLine($"Temperatura em Kelvin: {temp + 273.15}K");
        break;
    case "F":
        Console.WriteLine($"Temperatura em Celsius: {(temp - 32) / 1.8}C");
        Console.WriteLine($"Temperatura em Kelvin: {(temp - 32) / 18 + 273.15}K");
        break;
    case "K":
        Console.WriteLine($"Temperatura em Celsius: {temp - 273.15}C");
        Console.WriteLine($"Temperatura em Fahrenheit: {(temp - 273.15) * 1.8 + 32}F");
        break;
    default:
        Console.WriteLine("Unidade de medida inválida");
        break;
}

