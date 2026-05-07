
using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cola c=new Cola();
            int op;
            do
            {
                Console.Clear();

                Console.WriteLine("-----REPARTO DE PEDIDOS-----");
                Console.WriteLine("1.  Encolar");
                Console.WriteLine("2.  Desencolar");
                Console.WriteLine("3.  Destruir cola");
                Console.WriteLine("4.  Mostrar cola");
                Console.Write("Ingrese opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    case 1:
                        Persona p = new Persona();
                        Console.Write("Nombre: ");
                        p.nombre = Console.ReadLine();
                        Console.Write("Prioridad: ");
                        p.prioridad = int.Parse(Console.ReadLine());
                        c.Encolar(p);
                        break;
                    case 2:
                        Console.WriteLine("Persona atendida: ");
                        Persona aux = c.desencolar();
                        Console.WriteLine(aux);
                        break;
                    case 3:
                        c.Destruir();
                        break;
                    case 4:
                        c.Mostrar();
                        break;
                    default:
                        break;
                }

                Console.ReadKey();
            } while (op != 0);
        

        }
    }
}
