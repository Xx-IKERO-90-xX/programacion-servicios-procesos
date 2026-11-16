error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio2/Main.java:java/lang/System#
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio2/Main.java
empty definition using pc, found symbol in pc: java/lang/System#
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 720
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio2/Main.java
text:
```scala
package ejercicios.ejercicio2;

import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;

public class Main {
    public static void main(String[] args) throws InterruptedException {
        Capturador capturador = new Capturador();
        ScheduledExecutorService ses = Executors.newScheduledThreadPool(1);
        
        Runnable tarea = () -> {
            capturador.RealizaCaptura();
            System.out.println("Captura realizada.");
        };

        ScheduledExecutorService scheduler = Executors.newScheduledThreadPool(1);
        scheduler.scheduleAtFixedRate(tarea, 0, segundos, TimeUnit.SECONDS);

        S@@ystem.out.println("Tomando capturas... Pulsa ENTER para detener.");
        scanner.nextLine(); // El main se queda esperando aquí hasta que pulses Enter

        scheduler.shutdown();
        scanner.close();
        System.out.println("Capturas detenidas.");

    }
    
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: java/lang/System#