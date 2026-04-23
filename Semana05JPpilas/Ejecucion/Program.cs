using System;
using System.Collections.Generic;
using System.Text;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pila p = new Pila();
            p.Apilar('a');
            p.Apilar('b');
            p.Apilar('c');
            p.Apilar('d');
            p.Mostrar();
        }
    }
}
