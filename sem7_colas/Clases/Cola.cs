using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cola
    {
        public Nodo primero;
        public Nodo ultimo;

        public void Encolar(Persona p)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = p;

            if (primero == null) 
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            if (p.prioridad==1)//prioridad 1
            {
                if (primero.dato.prioridad==0)
                {
                    nuevo.sig = nuevo;
                    primero = nuevo;
                }
                else
                {
                    Nodo temp = primero;
                    while (temp.sig!=null && temp.sig.dato.prioridad==1)
                    {
                        temp = temp.sig;
                    }
                    nuevo.sig = temp.sig;
                    temp.sig = nuevo;

                }
            }
            else //prioridad 0
            {
                ultimo.sig = nuevo;
                ultimo = nuevo;
            }
        }
        public Persona desencolar()
        {
            Persona aux = null;
            if (primero != null)
            {
                aux = primero.dato;
                primero = primero.sig;
            }

            return aux;
        }
        public void Destruir()
        {
            primero = null;
            ultimo = null;
        }
        public void Mostrar()
        {
            Nodo temp = primero;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }
    }
}
