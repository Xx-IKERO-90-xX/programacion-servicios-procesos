package ejercicios.ejercicio1;

import java.util.Random;

public class Dado {
    private int id;

    public Dado(int id) {
        this.id = id;
    }

    public int tirar() {
        Random random = new Random();
        int result = random.nextInt(6) + 1;
        System.out.println("Tirando dado " + id);
        return result;
    }
}
