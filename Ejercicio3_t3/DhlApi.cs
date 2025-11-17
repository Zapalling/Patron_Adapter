using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_t3
{
        public class DhlApi
        {
            
            public string SchedulePickup(string address, double mass, string contactDetails)
            {
                
                return $"DHL Global: Envío registrado para {address} con {mass}kg. Ref: DKL{new Random().Next(1000)}";
            }
        }
}
