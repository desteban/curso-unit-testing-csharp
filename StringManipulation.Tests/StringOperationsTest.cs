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
         Podemos saltar algunas pruebas de ser necesario, para esto podemos pasar el
        parámetro Skip al Fact, este parámetro debe ser un string, el cual debe decir
        el motivo por el que se está omitiendo dicho test
         */
        [Fact(Skip = "Esta prueba está repetida, ConcatenateStrings()")]
        public void ConcatenateStrings_Skip()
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

        [Fact]
        public void QuantintyInWords()
        {
            string word = "cat";
            int quantity = 5;
            StringOperations stringOperations = new StringOperations();
            string result = stringOperations.QuantintyInWords(word, quantity);
            string optimalResult = "cinco cats";

            Assert.StartsWith("cinco", result);
            Assert.Contains("cat", result);
            Assert.Equal("cinco cats", result);
        }

        [Fact]
        public void GetStringLength_Null()
        {
            StringOperations stringOperations = new StringOperations();
            //var result = stringOperations.GetStringLength(null);

            Assert.ThrowsAny<ArgumentNullException>(() => stringOperations.GetStringLength(null));
        }


        [Fact]
        public void GetStringLength()
        {
            StringOperations stringOperations = new StringOperations();
            int result = stringOperations.GetStringLength("World");
            int optimalResult = 5;

            Assert.Equal(optimalResult, result);
        }

        [Fact]
        public void TruncateString_Exception()
        {
            StringOperations stringOperations = new StringOperations();

            Assert.ThrowsAny<ArgumentOutOfRangeException>(() => stringOperations.TruncateString("Awesome", 0));
        }

        [Fact]
        public void TruncateString_Full()
        {
            string word = "Awesome";
            int maxLenth = word.Length;
            StringOperations stringOperations = new StringOperations();
            string result = stringOperations.TruncateString(word, maxLenth);
            string optimalResult = word;

            Assert.Equal(optimalResult, result);

        }

        [Fact]
        public void TruncateString()
        {
            string word = "Awesome";
            int maxLenth = 4;
            StringOperations stringOperations = new StringOperations();
            string result = stringOperations.TruncateString(word, maxLenth);
            string optimalResult = "Awes";

            Assert.Equal(optimalResult, result);
        }


        /*
         Podemos reutilizar una prueba, esto con el fin de validar
        el comportamiento en varios escenarios, en este caso para
        validar varios números romanos

        Debemos utilizar [Theory]
        InlineData no permite pasarle parámetros al test
         */
        [Theory]
        [InlineData("V", 5)]
        [InlineData("X", 10)]
        [InlineData("M", 1000)]
        [InlineData("L", 50)]
        [InlineData("CL", 150)]

        public void FromRomanToNumber(string romanNumber, int expected)
        {
            StringOperations stringOperations = new StringOperations();
            int result = stringOperations.FromRomanToNumber(romanNumber);

            Assert.Equal(expected, result);
        }


    }
}
