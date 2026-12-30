using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.UnitTests.Domain.Validators
{
    public class CNPJValidatorTests
    {
        [Theory]
        [InlineData("12345678000195")]
        [InlineData("12.345.678/0001-95")]
        public void Normalize_DeveNormalizarCnpjValido(string cnpj)
        {
            const string esperado = "12345678000195";

            var resultado = CNPJValidator.Normalize(cnpj);

            Assert.Equal(esperado, resultado);
        }
        [Theory]
        [InlineData("123")]
        [InlineData("00000000000000")]
        [InlineData("12345678000199")]
        [InlineData("ABCDEFGHIJKLMN")]
        public void Normalize_DeveRejeitarCnpjInvalido(string cnpj)
        {
            Assert.Throws<DomainException>(() =>
            {
                CNPJValidator.Normalize(cnpj);
            });
        }
    }
}
