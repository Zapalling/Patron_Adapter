using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_t3
{
    internal class Observadores
    {
        // 1. Interfaz Implícita para los Observadores
        public interface IObserver
        {
            void aviso(string estado);
        }

        // 2. Observador Concreto: Cliente
        public class Cliente : IObserver
        {
            public void aviso(string estado)
            {
                Console.WriteLine($"[Cliente]: Notificación de cambio de estado a '{estado}'. Enviando email.");
            }
        }

        // 3. Observador Concreto: Proveedor
        public class Proveedor : IObserver
        {
            public void aviso(string estado)
            {
                Console.WriteLine($"[Proveedor]: Actualizando stock para el estado '{estado}'.");
            }
        }

        // 4. Observador Concreto: Dashboard
        public class Dashboard : IObserver
        {
            public void aviso(string estado)
            {
                Console.WriteLine($"[Dashboard]: Actualizando panel visual con estado '{estado}'.");
            }
        }

        // 5. Observador Concreto: SIST INT (Sistema Interno)
        public class SIST_INT : IObserver
        {
            public void aviso(string estado)
            {
                Console.WriteLine($"[SIST_INT]: Registro interno actualizado a '{estado}'.");
            }
        }
    }
}
