error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java:
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java
empty definition using pc, found symbol in pc: 
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 588
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejercicios/ejercicio1/Partida.java
text:
```scala
package ejercicios.ejercicio1;

public class Partida implements Runnable {
    private int id;
    private int numDados;

    public Partida(int id, int numDados) {
        this.id = id;
        this.numDados = numDados;
    }

    public void lanzarDado(int num) {
        Dado dado = new Dado(num);
        int result = dado.tirar();
        System.out.println("Dado " + num + " = " + result);
    }

    @Override
    public void run() {
        for (int i = 1; i <= numDados; i++) {
            try {
                Dado dado = new Dado(num);
        int result@@ = dado.tirar();
        System.out.println("Dado " + num + " = " + result);
            } catch (InterruptedException e) {
                System.out.println("[Partida " + id + "] Cancelada/Interrumpida.");
                Thread.currentThread().interrupt();
            }
        }
    }
    
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: 