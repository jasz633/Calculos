using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    /// <summary>
    /// Implementa operações aritméticas
    /// </summary>
    internal static class Aritmetica
    {
        /// <summary>
        /// Tipo de conversão de Temperaturas a executar
        /// </summary>
        public enum ConversaoTemperatura
        {
            Nulo=0,
            CelsiusFahrenheight,
            FahrenheightCelsius
        }
        /// <summary>
        /// Operação Soma
        /// </summary>
        /// <returns>Retorna a operação soma de dois números</returns>
        public static int Somar(int x, int y)
        {
            return x + y;
        }
        /// <summary>
        /// Operação Subtração
        /// </summary>
        /// <returns>Retorna a operação subtração de dois números</returns>
        public static int Subtrair(int x, int y)
        {
            return x - y;
        }

        public static double ConverterTemperatura(ConversaoTemperatura conversao, double temperatura)
        {
            if (conversao == ConversaoTemperatura.CelsiusFahrenheight)
            {
                return (temperatura * 1.800 + 32);
            }
            else if (conversao == ConversaoTemperatura.FahrenheightCelsius)
            {
                return ((temperatura - 32) / 1.800);
            }
            return -1;
        }
    }
}
