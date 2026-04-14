using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Application.Helpers
{
    public static class NormalizerHelper
    {
        // Normaliza texto (trim + mayúsculas)
        public static string NormalizeText(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim().ToUpperInvariant();
        }

        // Capitaliza (opcional para nombres)
        public static string ToTitleCase(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(value.Trim().ToLower());
        }

        // Validación segura de fechas
        public static DateOnly? ParseDate(string value)
        {
            if (DateOnly.TryParse(value, out var date))
                return date;

            return null;
        }

        // Validación de números positivos
        public static bool IsValidNumber(decimal value)
        {
            return value > 0;
        }

        // Validación general de string
        public static bool IsValidString(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }
    }
}
