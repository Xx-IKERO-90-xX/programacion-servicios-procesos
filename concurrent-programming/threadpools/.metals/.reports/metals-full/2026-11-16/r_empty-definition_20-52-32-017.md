error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java:java/lang/Throwable#printStackTrace().
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java
empty definition using pc, found symbol in pc: java/lang/Throwable#printStackTrace().
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 676
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java
text:
```scala
package ejercicios.ejercicio1;

import java.util.ArrayList;
import java.util.List;

public class Partida implements Runnable {
    private int id;
    private int numDados;
    private List<Integer> results = new ArrayList();

    public Partida(int id, int numDados) {
        this.id = id;
        this.numDados = numDados;
    }


    @Override
    public void run() {
        for (int i = 1; i <= numDados; i++) {
            Dado dado = new Dado(i);
            int result = dado.tirar();
            results.add(result);
            try {
                Thread.sleep(100);
            } catch (InterruptedException e) {
                e.printS@@tackTrace();
            }
        }

        for (int i = 0; i < results.size(); i++) {
            System.out.println("Dado " + i + " = " + results.get(i));
        }
    }
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: java/lang/Throwable#printStackTrace().