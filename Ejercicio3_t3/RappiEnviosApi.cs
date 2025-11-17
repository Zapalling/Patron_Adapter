using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_t3
{

        
        public class RappiEnviosApi
        {
            
            public string CreateShipmentJson(string jsonPayload)
            {
                
                if (jsonPayload.Contains("\"peso\":"))
                {
                    return $"RappiEnvios: Recojo programado. Código de Rastreo: RA{new Random().Next(1000)}";
                }
                return "RappiEnvios: Error en formato de datos.";
            }
        }
    
}
