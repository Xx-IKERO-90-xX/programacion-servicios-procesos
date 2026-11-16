error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejemplo2/Main.java:java/io/PrintStream#println(+8).
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejemplo2/Main.java
empty definition using pc, found symbol in pc: java/io/PrintStream#println(+8).
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 2608
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejemplo2/Main.java
text:
```scala
package ejemplo2;

import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.ThreadPoolExecutor;

public class Main {
    public static int contadorHilos = 0;

    public static void lanzarHilo(int numHilo, ExecutorService executor) {
        System.out.println("Lamzamos hilo " + numHilo + ".");
        Contador c = new Contador(numHilo);
        contadorHilos++;
        executor.execute(c);
    }

    public static void main(String[] args) {
        ExecutorService executor = Executors.newCachedThreadPool();
        ThreadPoolExecutor pool = (ThreadPoolExecutor) executor;

        System.out.println("Hilos en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());
        System.out.println("Lanzamos hilo 0 y 1.");

        Contador c = new Contador(contadorHilos);
        executor.execute(c);
        contadorHilos++;
        c = new Contador(contadorHilos);
        contadorHilos++;
        System.out.println("Hilos en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());


        System.out.println("Esperamos 1 segundo.");

        try {
            Thread.sleep(1000);
        } catch (InterruptedException e) {
            e.printStackTrace();
        }

        System.out.println("Hilo en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());
        
        System.out.println("Lanzamos hilo 2");
        c = new Contador(contadorHilos);
        contadorHilos++;
        executor.execute(c);
        System.out.println("Hilos en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());

        System.out.println("Esperamos 70 segundos.");
        try {
            Thread.sleep(7000);
        } catch (InterruptedException e) {
            e.printStackTrace();
        }
        System.out.println("Hilos en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());

        System.out.println("Lanzamos Hilo 3");
        c = new Contador(contadorHilos);
        contadorHilos++;
        executor.execute(c);

        System.out.println("Lanzamos Hilo 4");
        c = new Contador(contadorHilos);
        contadorHilos++;
        executor.execute(c);

        System.out.println("Lanzamos Hilo 5");
        c = new Contador(contadorHilos);
        contadorHilos++;
        executor.execute(c);

        System.out.println("Hilos en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());

        System.out.println@@("Esperamos 70 segundos.");
        try {
            Thread.sleep(7000);
        } catch (InterruptedException e) {
            e.printStackTrace();
        }
        System.out.println("Hilos en el pool: " + pool.getPoolSize() + " Hilos activos: " + pool.getActiveCount());

        executor.shutdown();
    }
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: java/io/PrintStream#println(+8).