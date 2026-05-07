using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Clases
{
    public class Persona
    {
        public string nombre;
        public int prioridad;

        /*public Persona(string n, int p)
        {
            nombre = n;
            prioridad = p;
        }*/
        public override string ToString()
        {
            return $"-------------------------------\n" + $"NOMBRE: {nombre}\n" + $"PRIORIDAD: {prioridad}\n" + $"-------------------------------";
            
        }
    }
}