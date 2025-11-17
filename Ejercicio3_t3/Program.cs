
using Ejercicio3_t3;
using System;
using static Ejercicio3_t3.Interface_Subc;
using static Ejercicio3_t3.Observadores;

public class SistemaCentral
{

    public static void Main(string[] args)
    {

        IProveedorEnvio proveedorDHL = new DhlAdapter();
        Console.WriteLine("--- Enviando a DHL ---");
        string resultadoDHL = proveedorDHL.SolicitarRecojo("Calle Luna 456", 12.0, "Maria Gómez");
        Console.WriteLine($"Respuesta: {resultadoDHL}\n");


        IProveedorEnvio proveedorRappi = new RappiEnviosAdapter();
        Console.WriteLine("--- Enviando a RappiEnvios ---");
        string resultadoRappi = proveedorRappi.SolicitarRecojo("Av. Sol 123", 5.5, "Juan Pérez");
        Console.WriteLine($"Respuesta: {resultadoRappi}");
        var pedido = new Pedido();

        // 2. Crear los Observadores
        var cliente = new Cliente();
        var proveedor = new Proveedor();
        var dashboard = new Dashboard();
        var sistInt = new SIST_INT();

        // 3. Suscribir los Observadores (usas el GestorSuscripciones del Pedido)
        pedido.GestorSuscripciones.suscribirse(cliente);
        pedido.GestorSuscripciones.suscribirse(proveedor);
        pedido.GestorSuscripciones.suscribirse(dashboard);
        pedido.GestorSuscripciones.suscribirse(sistInt);

        // 4. Cambios de Estado que activan la notificación
        pedido.CambiarEstado("Validado");

        // Un Observador se desuscribe
        pedido.GestorSuscripciones.quitaSubc(sistInt);

        pedido.CambiarEstado("En Ruta");

        Console.ReadKey();
    }

}
