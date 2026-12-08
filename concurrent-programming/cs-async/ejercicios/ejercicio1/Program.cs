using System.Threading.Tasks;

public class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Empezando a preparar la paella... \n");

        Task tareaCaldo = PrepararCaldoAsync();
        Task tareaCalentar = CalentarPaellaAsync();
        Task tareaSofreir = SofreirIngredientesAsync();

        await Task.WhenAll(tareaCaldo, tareaCalentar, tareaSofreir);

        Console.WriteLine("Caldo preparado y calentado e ingredientes sofreidos...");

        await EcharCaldoAsync();
        await CocinarAsync();

        Console.WriteLine("Parea lista!!!");
    }

    static async Task PrepararCaldoAsync() 
    {
        Console.WriteLine("[INICIO] Preparando Caldo...");
        await Task.Delay(3000);
        Console.WriteLine("[FINAL] Caldo preparado.");
    }

    static async Task CalentarPaellaAsync()
    {
        Console.WriteLine("[INICIO] Calentando paella...");
        await Task.Delay(1500);
        Console.WriteLine("[FINAL] Paella calentada.");
    }

    static async Task SofreirIngredientesAsync()
    {
        Console.WriteLine("[INICIO] Sofrerir ingredientes...");
        await Task.Delay(2500);
        Console.WriteLine("[FINAL] Ingredientes Sofreidos.");
    }

    static async Task EcharCaldoAsync()
    {
        Console.WriteLine("[INICIO] Echar caldo...");
        await Task.Delay(1000);
        Console.WriteLine("[FINAL] Caldo echado.");
    }

    static async Task CocinarAsync()
    {
        Console.WriteLine("[INICIO] Cocinando...");
        await Task.Delay(3000);
        Console.WriteLine("[FINAL] Cocina finalizada.");
    }
}