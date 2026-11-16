package ejercicios.ejercicio1;

import java.util.ArrayList;
import java.util.List;
import java.util.Scanner;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

public class Main {
    public static int numPartidas = 0;
    public static boolean seguirJugando = true;

    public static boolean preguntarSeguirJugando(Scanner scanner) {
        System.out.println("¿Quieres seguir jugando? (Y/N)");
        String response = scanner.nextLine().trim();

        if (response.equalsIgnoreCase("N") || response.equalsIgnoreCase("No")) {
            return false;
        }
        return true;
    }

    public static int inputNumDados(Scanner scanner) {
        System.out.print("Indica cuántos dados hay que lanzar: ");
        int numDados = scanner.nextInt();
        scanner.nextLine();

        numPartidas++;
        System.out.println("Has elegido lanzar " + numDados + " dados. Creando partida " + numPartidas);
        return numDados;
    }

    public static List<Integer> pedirNumeros(Scanner scanner) {
        List<Integer> numerosPedidos = new ArrayList();
        boolean ingresar = true;
        
        while (ingresar) {
            System.out.println("Ingresa número: ");
            int num = scanner.nextInt();
            scanner.nextLine();
            
            numerosPedidos.add(num);

            System.out.println("¿Quieres ingresar más? (Y/N)");
            String response = scanner.nextLine().trim();

            if (response.equalsIgnoreCase("N") || response.equalsIgnoreCase("No")) {
                ingresar = false;
            }
        }
        
        return numerosPedidos;
    }

    public static void main(String[] args) throws InterruptedException {
        Scanner scanner = new Scanner(System.in);
        ExecutorService executor = Executors.newFixedThreadPool(2);
        boolean seguirJugando = true;
        

        while (seguirJugando) {
            int numDados = inputNumDados(scanner);
            List<Integer> numeroPedidos = pedirNumeros(scanner);
            
            Partida partida = new Partida(numPartidas, numDados, numeroPedidos);
            executor.execute(partida);

            seguirJugando = preguntarSeguirJugando(scanner);
        }

        executor.shutdown();
        scanner.close(); 
        System.out.println("¡Gracias por Jugar!!");
    }
}
