using System;
using System.Collections.Generic;

namespace Ejercicio3.Modelos
{
    public class Vehiculo:IImportable,IComparable<Vehiculo>
    {
        public string Patente {  
            get;
            set; 
        }

        public int CantidadMultas { 
            get { 
                return multas.Count; 
            } 
        }

        public double ImporteTotal { 
            get { 
                double total = 0;
                foreach (Multa m in multas)
                {
                    total += m.Importe;
                };
                return total;
            } 
        }

        public List<Multa> multas = new List<Multa>();

        public Vehiculo(string patente) {
        Patente = patente;
        }

        public Multa VerMulta(int idx)
        {
            return multas[idx];
        }

        public void AgregarMulta(Multa multa)
        {
            multas.Add(multa);

        }

        public bool Importar(string xml)
        {
            return false;
        }

        public int CompareTo(Vehiculo other)
        {
            throw new NotImplementedException();
        }

    }
}
