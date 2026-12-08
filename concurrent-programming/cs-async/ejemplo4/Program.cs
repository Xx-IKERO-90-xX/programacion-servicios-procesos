using System.Threading.Tasks;


public class Program
{
    static void Main(string[] args)
    {
        Action<string> callback = (result) =>
        {
            Console.WriteLine($"Callback recibido con resultado: {result}");
        };

        EjecutarTarea(callback);
        Console.ReadLine();
    }

    static void EjecutarTarea(Action<string> callback)
    {
        Task.Run(() => {
            Task.Delay(2000).Wait();
            string result = "Operación completada.";
            callback(result);
         });
    }
}