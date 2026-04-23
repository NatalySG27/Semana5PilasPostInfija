using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Clases
{
    public class Pila
    {
        public Nodo cima = null;

        public void Apilar(char c)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = c;

            if(cima == null)
            {
                cima = nuevo;
            }
            else
            {
                nuevo.siguiente = cima;
                cima = nuevo;
            }
        }

        public void Mostrar()
        {
            Nodo temp = cima;
            while ( temp != null )
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;
            }
        }

        public char Peek()
        {
            return cima.dato;
        }

        public char Desapilar()
        {
            if (cima == null)
            {
                Console.Write("Lista Vacía");
                return '\0';
            }
            char dato = cima.dato;
            cima = cima.siguiente;
            return dato;
        }

        public string DesapilarTodo()
        {
            string resultado = "";

            while (cima != null)
            {
                resultado += Desapilar();
            }

            return resultado;
        }

        public bool EstaVacia()
        {
            return cima == null;
        }
    }
}
