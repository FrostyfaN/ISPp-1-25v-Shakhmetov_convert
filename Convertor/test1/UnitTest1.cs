using Convertors;

namespace test1
{
    public class UnitTest1
    {
        [Fact]
        public void History_Is_Clear()
        {
            //Arrange
            Converter conv = new Converter();
            //Act
            conv.GetHistory();
            //Assert
            Assert.Empty(conv.GetHistory());
        }
        [Fact]
        public void Celsius_To_Fahrenheit()
        {
            //Arrange
            double celsius = 10;
            Converter conv = new Converter();
            //Act
            double result = conv.CelsiusToFahrenheit(celsius);
            //Assert
            Assert.Equal(50, result);
        }
        [Fact]
        public void Celsius_To_Fahrenheit_Negative()
        {
            //Arrange
            double celsius = -10;
            Converter conv = new Converter();
            //Act
            double result = conv.CelsiusToFahrenheit(celsius);
            //Assert
            Assert.Equal(0, result);
        }
        [Fact]
        public void Fahrenheit_To_Celsius_History()
        {
            //Arrange
            double fahrenheit = 10;
            Converter conv = new Converter();
            //Act
            conv.FahrenheitToCelsius(fahrenheit);
            //Assert
            Assert.Contains("10 °F -> -12,222 °C", conv.GetHistory());
        }
        [Fact]
        public void Fahrenheit_To_Celsius()
        {
            //Arrange
            double fahrenheit = 100;
            Converter conv = new Converter();
            //Act
            double result = conv.FahrenheitToCelsius(fahrenheit);
            //Assert
            Assert.Equal(37.778, result);
        }
        [Fact]
        public void Arshin_To_Meters()
        {
            //Arrange
            double arsh = 100;
            Converter conv = new Converter();
            //Act
            double result = conv.ArshToMeters(arsh);
            //Assert
            Assert.Equal(71.12, result);
        }
        [Fact]
        public void Metres_To_Arshin()
        {
            //Arrange
            double metr = 10;
            Converter conv = new Converter();
            //Act
            double result = conv.MetersToArsh(metr);
            //Assert
            Assert.Equal(14.061, result);
        }
        [Fact]
        public void Kg_To_Zoltnik()
        {
            //Arrange
            double kg = 1;
            Converter conv = new Converter();
            //Act
            double result = conv.KilogramsToZoltnik(kg);
            //Assert
            Assert.Equal(234.426, result);
        }
        [Fact]
        public void Zolotnik_To_Kg()
        {
            //Arrange
            double zolotnik = 1000;
            Converter conv = new Converter();
            //Act
            double result = conv.ZolotnikToKilograms(zolotnik);
            //Assert
            Assert.Equal(4.266, result);
        }
        [Fact]
        public void Operation_not_Clear()
        {
            //Arrange
            double zolotnik = 1000;
            double kg = 1;
            Converter conv = new Converter();
            //Act
            conv.KilogramsToZoltnik(zolotnik);
            conv.KilogramsToZoltnik(kg);
            //Assert
            Assert.NotEmpty(conv.GetHistory());
        }

        [Fact]
        public void Clear_Operation()
        {
            //Arrange
            double zolotnik = 1000;
            double kg = 1;
            Converter conv = new Converter();
            //Act
            conv.KilogramsToZoltnik(zolotnik);
            conv.KilogramsToZoltnik(kg);
            conv.ClearHistory();
            //Assert
            Assert.Empty(conv.GetHistory());
        }

    }
}