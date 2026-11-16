error id: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejemplo1/Main.java:_empty_/Contador#
file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejemplo1/Main.java
empty definition using pc, found symbol in pc: _empty_/Contador#
empty definition using semanticdb
empty definition using fallback
non-local guesses:

offset: 344
uri: file:///C:/Users/Ikero/Desktop/programación-servicios-procesos/concurrent-programming/threadpools/src/ejemplo1/Main.java
text:
```scala
package ejemplo1;

import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

public class Main {
    public static int contadorHilos = 0;

    public static void main(String[] args) {
        ExecutorService executor = Executors.newFixedThreadPool(2);

        for (int i = 1; i <= 10; i++) {
            @@Contador c = new Contador(contadorHilos);
            executor.execute(c);
            contadorHilos++;
        }

        executor.shutdown();
    }
    
}

```


#### Short summary: 

empty definition using pc, found symbol in pc: _empty_/Contador#