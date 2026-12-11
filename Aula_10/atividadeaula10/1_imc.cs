double imc, altura, peso;

Console.WriteLine("Digite seu peso (em kg): ");
peso = double.Parse(Console.ReadLine());

Console.WriteLine("Agora, digite sua altura (em metros): ");
altura = double.Parse(Console.ReadLine());

imc = peso / (altura * altura);

if (imc < 18.5)
{
    Console.WriteLine($"Seu IMC é {imc:F2}. Você está abaixo do peso.");
}
else if (imc >= 18.5 && imc < 24.9)
{
    Console.WriteLine($"Seu IMC é {imc:F2}. Você está com peso normal.");
}
else if (imc >= 25 && imc < 29.9)
{
    Console.WriteLine($"Seu IMC é {imc:F2}. Você está com sobrepeso.");
}
else
{
    Console.WriteLine($"Seu IMC é {imc:F2}. Você está com obesidade.");
}