

Console.Write("Altura (m)..: ");
Console.WriteLine("Exercício IMC");
Console.WriteLine("Calcule o índice de massa corporal de uma pessoa, dados altura (em m) e peso (em kg).");
Console.WriteLine("IMC = peso / altura²\n");

Console.Write("Altura (m)..: ");
double altura = Convert.ToDouble(Console.ReadLine());

Console.Write("Peso (kg)...: ");
double peso = Convert.ToDouble(Console.ReadLine());

double imc = peso / Math.Pow(altura, 2);

Console.WriteLine($"\nIMC: {imc:F1} kg/m²");
