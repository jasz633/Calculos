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
        /// Tipo de conversão de Distancias a executar
        /// </summary>
        public enum ConversaoDistancia
        {
            Nulo = 0,
            MetrosMilhas,
            MilhasMetros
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
        /// <summary>
        /// Implementa método de conversão Metros<->Milhas
        /// </summary>
        /// <param name="conversao">A conversao a efetuar.</param>
        /// <param name="distancia">A distancia a converter.</param>
        /// <returns>Retorna a operação de Conversão entre as distancias Metros a Milhas</returns>
        public static double ConverterDistancias(ConversaoDistancia conversao, double distancia)
        {
            if (conversao == ConversaoDistancia.MetrosMilhas)
            {
                return (distancia * 0.0006213712);
            }
            else if (conversao == ConversaoDistancia.MilhasMetros)
            {
                return ((distancia * 1609.344);
            }
            return -1;
        }
    }
}
