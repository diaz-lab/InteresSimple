using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        // Calcula el interés del periodo
        public static decimal CalcularInteresDelPeriodo(
            decimal capital,
            decimal tasa,
            decimal tiempo)
        {
            return capital * (tasa / 100) * tiempo;
        }

        // Calcula el importe total pagado
        public static decimal CalcularImporteTotalPagado(
            decimal capital,
            decimal tasa,
            decimal tiempo)
        {
            decimal interes = CalcularInteresDelPeriodo(
                capital, tasa, tiempo);

            return capital + interes;
        }
    }
}
