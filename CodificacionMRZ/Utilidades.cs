using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodificacionMRZ
{
    public class Utilidades
    {
        // Convierte un carácter a su valor numérico según ICAO 9303
        private static int CharToValue(char c)
        {
            if(char.IsDigit(c)) return c - '0';
            if(c >= 'A' && c <= 'Z') return c - 'A' + 10;
            if(c == '<') return 0;
            throw new ArgumentException($"Carácter inválido: {c}");
        }

        // Calcula el dígito de control de una cadena
        public static char CalculoDC(string cadena)
        {
            int[] weights = { 7, 3, 1 };
            int total = 0;
            for(int i = 0; i < cadena.Length; i++)
            {
                total += CharToValue(cadena[i]) * weights[i % 3];
            }
            return (total % 10).ToString()[0];
        }

        // Valida un dígito de control dado
        public static bool ValidaDC(string cadena, char digitoControl)
        {
            return CalculoDC(cadena) == digitoControl;
        }

        public static string QuitarEspacios(string cadena)
        {
            string[] cadenaSplit = cadena.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string cadenaSalida = cadenaSplit.Length > 1 ? $"{cadenaSplit[0]}<{cadenaSplit[1]}" : cadenaSplit[0];
            return cadenaSalida;

        }

        public static string FormateoFecha(string cadena)
        {
            string fechaFormateada;

            return fechaFormateada = DateTime.ParseExact(cadena, "dd/MM/yyyy", null).ToString("yyMMdd");
        }

        public static string FormateoFechaValido(string cadena)
        {

            string fechaFormateada;
            return fechaFormateada = DateTime.ParseExact(cadena, "yyMMdd", null).ToString("dd/MM/yyyy");
        }
    }
}

