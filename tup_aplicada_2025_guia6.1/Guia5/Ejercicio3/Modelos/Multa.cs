using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3.Modelos
{
    public class Multa:IImportable
    {
        public double Importe { get; set; }
        public Multa() { }
        public Multa(double n) {
            Importe = n;
        }

        public override string ToString()
        {
            return $@"{Importe}";
        }

        public bool Importar(string xml) 
        {  
            return false; 
        }

    }
}
