using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ejercicio3_t3.Observadores;

namespace Ejercicio3_t3
{
    internal class Interface_Subc
    {
        // 6. CC(Interface) Subc (El Sujeto que maneja las suscripciones)
        public class CC_Interface_Subc
        {
            private List<IObserver> _subscritos = new List<IObserver>();

            // Métodos según el diagrama
            public void suscribirse(IObserver observador)
            {
                _subscritos.Add(observador);
                Console.WriteLine($"{observador.GetType().Name} suscrito.");
            }

            public void quitaSubc(IObserver observador)
            {
                _subscritos.Remove(observador);
                Console.WriteLine($"{observador.GetType().Name} desuscrito.");
            }

            public void avisar(string estado)
            {
                Console.WriteLine("\n*** Ejecutando aviso() a todos los suscriptores ***");
                foreach (var subc in _subscritos)
                {
                    subc.aviso(estado);
                }
            }
        }

        // 7. Pedido (El Contexto que interactúa con el Sujeto)
        public class Pedido
        {
            private readonly CC_Interface_Subc _gestorSuscriptor;
            private string _estadoActual;

            public Pedido()
            {
                // El Pedido tiene una referencia al CC(Interface) Subc
                _gestorSuscriptor = new CC_Interface_Subc();
            }

            public CC_Interface_Subc GestorSuscripciones => _gestorSuscriptor;

            // Simula los cambios de estado (Validado, En Ruta, Entregado)
            public void CambiarEstado(string nuevoEstado)
            {
                if (_estadoActual != nuevoEstado)
                {
                    _estadoActual = nuevoEstado;
                    Console.WriteLine($"\n==> El Pedido ha cambiado a: {_estadoActual}");

                    // Cuando el estado cambia, se pide al Sujeto que notifique
                    _gestorSuscriptor.avisar(_estadoActual);
                }
            }
        }
    }
}
