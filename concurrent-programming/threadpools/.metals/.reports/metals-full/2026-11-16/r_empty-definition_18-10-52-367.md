error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Main.java:java/lang/String#
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Main.java
empty definition using pc, found symbol in pc: java/lang/String#
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 1026
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Main.java
text:
```scala
package ejercicios.ejercicio1;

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
        scanner.nextLine(); // Limpiamos el buffer del intro

        numPartidas++;
        System.out.println("Has elegido lanzar " + numDados + " dados. Creando partida " + numPartidas);
        return numDados;
    }

    public static void main(St@@ring[] args) throws InterruptedException {
        ExecutorService executor = Executors.newFixedThreadPool(2);
        while (seguirJugando) {
            int numDados = inputNumDados();
            System.out.println("Creando partida " + numPartidas);
            Partida partida = new Partida(numPartidas, numDados);
            executor.execute(partida);
        }
        executor.shutdown();
        System.out.println("Gracias por Jugar!!");
    }   
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: java/lang/String#