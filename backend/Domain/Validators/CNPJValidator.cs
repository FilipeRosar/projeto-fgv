using FgvVendas.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Validators
{
      public static class CNPJValidator
    {
        public static string Normalize(string cnpj)
        {
            cnpj = cnpj.Trim()
                .Replace(".", "")
                .Replace("/", "")
                .Replace("-", "");

            if (cnpj.Length != 14 ||
                !cnpj.All(char.IsAsciiDigit) ||
                cnpj.Distinct().Count() == 1)
            {
                throw new DomainException("CNPJ inválido.");
            }

            int[] firstWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] secondWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

            int first = CalculateDigit(cnpj[..12], firstWeights);
            int second = CalculateDigit(cnpj[..12] + first, secondWeights);

            if (cnpj != cnpj[..12] + first + second)
                throw new DomainException("CNPJ inválido.");

            return cnpj;
        }

        private static int CalculateDigit(string value, int[] weights)
        {
            int sum = 0;

            for (int i = 0; i < weights.Length; i++)
            {
                sum += (value[i] - '0') * weights[i];
            }

            int remainder = sum % 11;

            return remainder < 2 ? 0 : 11 - remainder;
        }
    }
}
