package ejercicios.ejercicio1;

import java.util.ArrayList;
import java.util.List;

public class Partida implements Runnable {
    private int id;
    private int numDados;
    private List<Integer> results = new ArrayList();
    private List<Integer> resultsPedidos;

    public Partida(int id, int numDados, List<Integer> resultsPedidos) {
        this.id = id;
        this.numDados = numDados;
        this.resultsPedidos = resultsPedidos;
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
                e.printStackTrace();
            }
        }

        boolean[] yaEncontrado = new boolean[resultsPedidos.size()];
        int coincidencias = 0;

        // Recorremos los dados que acabamos de tirar (i)
        for (int i = 0; i < results.size(); i++) {
            int dadoObtenido = results.get(i);

            // Buscamos si ese dado coincide con alguno de los pedidos (j)
            for (int j = 0; j < resultsPedidos.size(); j++) {
                
                // Comprobamos: 1) Que coincida el número Y 2) Que ese pedido no estuviera ya usado
                if (!yaEncontrado[j] && dadoObtenido == resultsPedidos.get(j)) {
                    yaEncontrado[j] = true; // Lo marcamos como encontrado para no repetirlo
                    coincidencias++;
                    System.out.println("¡Coincidencia! El dado " + (i + 1) + " sacó un " + dadoObtenido);
                    break; // Dejamos de buscar para este dado y pasamos al siguiente (i)
                }
            }
        }

        // Al terminar el doble bucle, si coincidencias == resultsPedidos.size(), ¡has ganado la partida!
        if (coincidencias == resultsPedidos.size()) {
            System.out.println("¡Partida ganada! Se obtuvieron todos los resultados pedidos.");
        }
    }
}
