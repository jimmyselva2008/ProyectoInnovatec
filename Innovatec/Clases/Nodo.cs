using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovatec.Clases
{
    public class Nodo
    {
        public string Nombre { get; set; }
        public List<Nodo> Hijos { get; set; }

        public Nodo(string nombre)
        {
            Nombre = nombre;
            Hijos = new List<Nodo>();
        }
        public override string ToString() => Nombre;

        public bool Buscar(string nombre)
        {
            if (this.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                return true;

            foreach (var hijo in Hijos) // lista de hijos de tipo Nodo
            {
                if (hijo.Buscar(nombre))
                    return true;
            }
            return false;
        }

        public int GetLevelOf(string nombre, int nivelActual)
        {
            if (this.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                return nivelActual;

            foreach (var hijo in Hijos) 
            {
                int nivel = hijo.GetLevelOf(nombre, nivelActual + 1);
                if (nivel != -1) 
                    return nivel;
            }

            return -1;
        }



    }
}