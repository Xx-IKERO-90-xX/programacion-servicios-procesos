error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Main.java:java/lang/System#
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Main.java
empty definition using pc, found symbol in pc: java/lang/System#
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 828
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

    public static int inputNumDados() {
        Scanner scanner = new Scanner(System.in);
        
        System.out.println("Indica cuántos dados hay que lanzar: ");
        int numDados = scanner.nextInt();

        System.out.println("Has elegido lanzar " + numDados + " dados.");
        
        scanner.close();
        numPartidas++;
        
        return numDados;
    }

    public static void main(String[] args) throws InterruptedException {
        while (seguirJugando) {
            int numDados = inputNumDados();
            System@@.out.println("Creando partida " + numPartidas);
            ExecutorService executor = Executors.newFixedThreadPool(2);
            Partida partida = new Partida(numPartidas, numPartidas);

            executor.execute(partida);
        }

        System.out.println("Fin de la partida");
        
    }   
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: java/lang/System#