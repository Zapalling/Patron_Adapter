using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_t3
{
      public interface IProveedorEnvio
      {
            string SolicitarRecojo(string direccion, double pesoKg, string datosCliente);
      }

}
