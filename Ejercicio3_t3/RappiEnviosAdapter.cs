using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_t3
{

        
        public class RappiEnviosAdapter : IProveedorEnvio
        {
            private readonly RappiEnviosApi _rappiApi = new RappiEnviosApi();

            public string SolicitarRecojo(string direccion, double pesoKg, string datosCliente)
            {

                string rappiJson = $@"{{""direccion"": ""{direccion}"", ""peso"": {pesoKg}, ""cliente"": ""{datosCliente}""}}";

                return _rappiApi.CreateShipmentJson(rappiJson);
            }
        }
    
}
