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
    }
}
