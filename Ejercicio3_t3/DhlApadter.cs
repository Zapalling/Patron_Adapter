using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_t3
{
        public class DhlAdapter : IProveedorEnvio 
        {
           
            private readonly DhlApi _dhlApi = new DhlApi();

            public string SolicitarRecojo(string direccion, double pesoKg, string datosCliente)
            {
                return _dhlApi.SchedulePickup(direccion, pesoKg, datosCliente);
            }
        }
}
