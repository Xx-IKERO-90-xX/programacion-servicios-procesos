using System.Threading.Tasks;

public class Program
{
    static async Task Main(string[] args) 
    {
        Task<long> t = FibonacciAsync(40);

        // Mostramos los resultados del 1 al 10.
        Console.WriteLine("Mostrando números del 1 al 10:");
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
            await Task.Delay(2000);
        }

        long resultado = await t;
        Console.WriteLine("El resultado de la suma de la secuencia de Fibonacci es: " + resultado);
    }

    static long Fibonacci(int n)
    {
        if (n <= 1)
            return n;
        else
            return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static async Task<long> FibonacciAsync(int n)
    {
        long resultado = await Task.Run(()=> 
        {
            return Fibonacci(n);
        });

        return resultado;
    }
}