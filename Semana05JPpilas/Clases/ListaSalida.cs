using System;
using System.Collections.Generic;
using System.Text;

namespace Clases
{
    public class ListaSalida
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        public void AgregarSalida(char c)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = c;

            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.siguiente = nuevo;
                ultimo = nuevo;
            }
        }

        public string Imprimir()
        {
            string resultado = " ";
            Nodo temp = primero;
            while (temp != null)
            {
                resultado = resultado + temp.dato;
                temp = temp.siguiente;
            }
            return resultado;
        }
    }
}
