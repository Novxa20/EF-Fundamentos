
using System;

namespace Supermercado
{
    public static class Validaciones
    {
        public static bool ValidarDniRecursivo(string dni, int index)
        {
            if (string.IsNullOrEmpty(dni)) return false;
            if (index == dni.Length)
                return dni.Length == 8;
            if (!char.IsDigit(dni[index]))
                return false;
            return ValidarDniRecursivo(dni, index + 1);
        }

        public static bool ValidarCelularRecursivo(string celular, int index)
        {
            if (string.IsNullOrEmpty(celular)) return false;
            if (index == celular.Length)
                return celular.Length == 9;
            if (!char.IsDigit(celular[index]))
                return false;
            return ValidarCelularRecursivo(celular, index + 1);
        }
    }
}
