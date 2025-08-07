// See https://aka.ms/new-console-template for more information

//Tipos basicos y cadenas
class Program
{
  static void Main()
  {
    int cantidad = 10;
    string articulo = "manzanas";
    string color = "verdes";
    var numero = 123;
    // Usando el nombre completamente calificado
    System.Console.WriteLine($"Tienes {cantidad} {articulo}.");
    WriteLine($"Tengo unas {articulo}{color}.");
    WriteLine("Tengo unas " + articulo + " " + color + ".");

    // Usando concatenación de cadenas
    System.Console.WriteLine("Tienes " + cantidad + " " + articulo + ".");

    // Usando string.Format
    System.Console.WriteLine(string.Format("Tienes {0} {1}.", cantidad, articulo));
    WriteLine(string.Format("Tienes {0} {1} {2}.", cantidad, articulo, color));

    // Usando interpolación (con directiva using)
    // Agrega 'using static System.Console;' al inicio del archivo para usar WriteLine directamente
    // WriteLine($"Tienes {cantidad} {articulo}.");
  }
}

