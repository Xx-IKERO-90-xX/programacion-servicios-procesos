package ejercicios.ejercicio2;

import java.io.File;
import java.util.Scanner;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);

        // 1. Pedir frecuencia y directorio
        System.out.print("Indica la frecuencia en segundos entre capturas: ");
        int segundos = Integer.parseInt(scanner.nextLine().trim());

        System.out.print("Indica el directorio donde guardar las capturas: ");
        String directorio = scanner.nextLine().trim();

        // Nos aseguramos de que el directorio exista (opcional, pero evita errores)
        new File(directorio).mkdirs();

        // 2. Instanciar Capturador con el directorio indicado
        Capturador capturador = new Capturador(directorio);

        // 3. Definir la tarea periódica
        Runnable tarea = () -> {
            capturador.RealizaCaptura();
            System.out.println("Captura realizada.");
        };

        // 4. Programar el hilo con ScheduledExecutorService
        ScheduledExecutorService scheduler = Executors.newScheduledThreadPool(1);
        scheduler.scheduleAtFixedRate(tarea, 0, segundos, TimeUnit.SECONDS);

        // 5. Esperar orden para detener
        System.out.println("Tomando capturas... Pulsa ENTER para detener.");
        scanner.nextLine();

        scheduler.shutdown();
        scanner.close();
        System.out.println("Capturas detenidas.");
    } 
}
