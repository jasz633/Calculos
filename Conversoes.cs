using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Calculos.Aritmetica;

namespace Calculos
{
    /// <summary>
    /// Implementa operações de Conversão
    /// </summary>
    internal static class Conversoes
    {
        /// <summary>
        /// Tipo de conversão de Temperaturas a executar
        /// </summary>
        public enum ConversaoTemperatura
        {
            Nulo = 0,
            CelsiusFahrenheight,
            FahrenheightCelsius
        }
        /// <summary>
        /// Implementa método de conversão Celsius<->Fahrenheight
        /// </summary>
        /// <param name="conversao">A conversao a efetuar.</param>
        /// <param name="temperatura">A temperatura a converter.</param>
        /// <returns>Retorna a operação de Conversão entre as temperaturas Celsius e Fahrenheight</returns>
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
