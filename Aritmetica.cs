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
    }
}
