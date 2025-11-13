using System;
using System.Collections.Generic;
using System.Text;

namespace StringManipulation.Tests
{
    public class StringOperationsTest
    {
        [Fact]
        public void ConcatenateStrings()
        {
            // Arrange
            var strOperation = new StringOperations();
            string str1 = "Hello";
            string str2 = "World";
            string optimalResult = $"{str1} {str2}";
            string result = strOperation.ConcatenateStrings(str1, str2);

            /*
             Validaciones, en este caso validamos que no retorne un nulo, que no sea un
            string vacío y que retorne los datos esperados
             */
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(optimalResult, result);
        }

        /*
         Cuando validamos funciones que retorne valores bool debemos validar los casos, esto
        con el fin de validar el correcto funcionamiento de la funcionalidad
        - validamos los escenarios cuando la respuesta debe ser true
        - validamos los escenarios cuando la respuesta debe ser false 
         */
        [Fact]
        public void IsPalindrome_True()
        {
            StringOperations stringOperations = new StringOperations();
            string word = "ekitike";
            var result = stringOperations.IsPalindrome(word);

            Assert.True(result);
        }

        [Fact]
        public void IsPalindrome_False()
        {
            StringOperations stringOperations = new StringOperations();
            string word = "dog";
            var result = stringOperations.IsPalindrome(word);

            Assert.False(result);
        }
    }
}
