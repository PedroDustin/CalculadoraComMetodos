using System;
using System.Collections.Generic;
using System.Text;

namespace ExemploMetodos
{
    internal class Calculadora
    {
        static int Soma(int numero1, int numero2)
        {
            return (numero1 + numero2);
        }
        static int Subtracao (int numero1, int numero2)
        {
            return (numero1 - numero2);
        }
        static int Multiplicacao(int numero1, int numero2)
        {
            return (numero1 * numero2);
        }
        static double Divisao (double numero1, double numero2)
        {
            return (numero1 / numero2);
        }

        public static void Main(string[]args)
        {
            int resultadoSoma = (Soma(10, 11));

            int resultadoSubtracao = (Subtracao(40, 20));

            int resultadoMultiplicacao = (Multiplicacao(10, 7));

            double resultadoDivisao = (Divisao(10, 20));

            Console.WriteLine("A soma dos dois números é:" + resultadoSoma);
            Console.WriteLine("A subtração dos dois números é:" + resultadoSubtracao);
            Console.WriteLine("A multiplicação dos dois números é:" + resultadoMultiplicacao);
            Console.WriteLine("A divisão dos dois números é:" + resultadoDivisao);
        }
    }
}
