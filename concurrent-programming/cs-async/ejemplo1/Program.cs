using System.Threading.Tasks;

public class Program
{
    static async Task Main(string[] args)
    {
        await PrepararCafe();
        await PrepararTostadas();
        Console.WriteLine("Desayuno Finalizado.");
        Console.ReadKey();
    }

    static async Task PrepararTostadas()
    {
        Console.WriteLine("Tostadas: Comenzamos a preparar las tostadas.");
        Console.WriteLine("Tostadas: Ponemos el pan a tostar");
        await Task.Delay(2000);
        Console.WriteLine("Tostadas: Echamos el aceite.");
        await Task.Delay(2000);
        Console.WriteLine("Tostadas: Ecamos sal.");
        await Task.Delay(2000);
        Console.WriteLine("Tostadas: Tostadas finalizadas.");
    }

    static async Task PrepararCafe()
    {
        Console.WriteLine("Cafe: Comenzamos  apreparar el café.");
        Console.WriteLine("Cafe: Ponemos la cafetera.");
        await Task.Delay(2000);
        Console.WriteLine("Cafe: Servimos el cafe en la taza.");
        await Task.Delay(2000);
        Console.WriteLine("Cafe: Echamos la leche.");
        await Task.Delay(2000);
        Console.WriteLine("Cafe: Café finalizado.");
    }
}