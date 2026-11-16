error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java:java/lang/Integer#
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java
empty definition using pc, found symbol in pc: java/lang/Integer#
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 197
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java
text:
```scala
package ejercicios.ejercicio1;

import java.util.List;

public class Partida implements Runnable {
    private int id;
    private int numDados;
    private List<Integer> results = new List<@@Integer>();

    public Partida(int id, int numDados) {
        this.id = id;
        this.numDados = numDados;
    }


    @Override
    public void run() {
        for (int i = 1; i <= numDados; i++) {
            Dado dado = new Dado(i);
            int result = dado.tirar();
            System.out.println("Dado " + i + " = " + result);
            try {
                Thread.sleep(1000);
            } catch (InterruptedException e) {
                e.printStackTrace();
            }
        }
    }
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: java/lang/Integer#