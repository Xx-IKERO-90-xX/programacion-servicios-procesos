using System;
using System.Threading.Tasks;

namespace ejemplo3
{
    class Tostada
    {
        private string ingredientes = "";
        
        public void AnyadirIngrediente(string ingrediente)
        {
            ingredientes += " " + ingrediente;
        }

        public override string ToString()
        {
            return "Tostada con " + ingredientes;
        }
    }

    class Tostadora
    {
        public async Task PrepararTostadas(int numTostadas, Action<Tostada> callback)
        {
            for (int i = 0; i < numTostadas; i++)
            {
                Console.WriteLine("Tostadas: Comenzamos a preparar las tostadas.");
                Console.WriteLine("Tostadas: Ponemos el pan a tostar.");
                await Task.Delay(2000);
                Console.WriteLine("Tostadas: Echamos aceite.");
                await Task.Delay(2000);
                Console.WriteLine("Tostadas: Echamos sal.");

                Tostada t = new Tostada();
                t.AnyadirIngrediente("aceite");
                t.AnyadirIngrediente("sal");

                Console.WriteLine("Tostadas: Tostadas finalizadas.");
                callback(t);
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Tostadora t = new Tostadora();
            Task tareaTostadora = t.PrepararTostadas(5, TostadasFinalizadas);
            await tareaTostadora;
            Console.WriteLine("Tostadas terminadas");
            Console.ReadKey();
        }

        static void TostadasFinalizadas(Tostada t)
        {
            t.AnyadirIngrediente("mermelada");
            Console.WriteLine("TOSTADAS FINALIZADAS " + t);
        }
    }
}