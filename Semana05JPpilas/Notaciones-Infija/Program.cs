using System;
using System.Collections.Generic;
using System.Text;
using Clases;

namespace Notaciones_Infija
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa ecuación infija: ");
            string infija = Console.ReadLine();
            string resultado = Postfija(infija);

            Console.WriteLine("Postfija: " + resultado);
        }

        static int Precedencia(char c)
        {
            if (c == '+' || c == '-') { return 1; }
            if (c == '*' || c == '/') { return 2; }
            return 0;
        }

        static string Prefija(string infija)
        {
            Pila p_operadores = new Pila();
            ListaSalida salida = new ListaSalida();

            for (int i = infija.Length - 1; i >= 0; i--)
            {
                char c = infija[i];
                if (char.IsLetterOrDigit(c))
                {
                    salida.AgregarSalida(c);
                }
                else if (c == ')')
                {
                    p_operadores.Apilar(c);
                }
                else if (c == '(')
                {
                    while (!p_operadores.EstaVacia() && p_operadores.Peek() != ')')
                    {
                        salida.AgregarSalida(p_operadores.Desapilar());
                    }
                    if (!p_operadores.EstaVacia())
                    {
                        p_operadores.Desapilar();
                    }
                }
                else
                {
                    while (!p_operadores.EstaVacia() && Precedencia(c) < Precedencia(p_operadores.Peek()))
                    {
                        salida.AgregarSalida(p_operadores.Desapilar());
                    }
                    p_operadores.Apilar(c);
                }
            }

            while (!p_operadores.EstaVacia())
            {
                salida.AgregarSalida(p_operadores.Desapilar());
            }
            return salida.Imprimir();
        }

        static string Postfija(string infija)
        {
            Pila p_operadores = new Pila();
            ListaSalida salida = new ListaSalida();

            for (int i = 0; i < infija.Length; i++)
            {
                char c = infija[i];

                if (char.IsLetterOrDigit(c))
                {
                    salida.AgregarSalida(c);
                }
                else if (c == '(')
                {
                    p_operadores.Apilar(c);
                }
                else if (c == ')')
                {
                    while (!p_operadores.EstaVacia() && p_operadores.Peek() != '(')
                    {
                        salida.AgregarSalida(p_operadores.Desapilar());
                    }

                    if (!p_operadores.EstaVacia())
                    {
                        p_operadores.Desapilar();
                    }
                }
                else
                {
                    while (!p_operadores.EstaVacia() && Precedencia(p_operadores.Peek()) >= Precedencia(c))
                    {
                        salida.AgregarSalida(p_operadores.Desapilar());
                    }

                    p_operadores.Apilar(c);
                }
            }

            while (!p_operadores.EstaVacia())
            {
                salida.AgregarSalida(p_operadores.Desapilar());
            }

            return salida.Imprimir();
        }
    }
}
