using System;
using System.Text.RegularExpressions;

namespace FundamentosAlgoritmos.Ejercicios
{
    public class ValidadorComprobante
    {
        public static bool ValidarComprobanteElectronico(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                return false;

            numero = numero.Trim();

            string patron = @"^[BF]\d{3}-\d{8}$";

            if (!Regex.IsMatch(numero, patron))
                return false;

            string[] partes = numero.Split('-');
            
            if (partes.Length != 2)
                return false;

            string serie = partes[0];
            string correlativo = partes[1];

            if (serie.Length != 4 || correlativo.Length != 8)
                return false;

            char letra = serie[0];
            if (letra != 'B' && letra != 'F')
                return false;

            return true;
        }
    }
}