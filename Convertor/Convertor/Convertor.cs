namespace Convertors
{
    public class Converter
    {
        private List<string> History = new List<string>();

        public double CelsiusToFahrenheit (double celsius)
        {
            if (celsius >= 0)
            {
                double result = (celsius * 9 / 5) + 32;
                result = Math.Round(result, 3);
                SaveHistory($"{celsius} °C -> {result} °F");
                return result;
            }
            else return 0;
        }
        public double FahrenheitToCelsius(double fahrenheit)
        {
            if (fahrenheit >= 0)
            {
                double result = (fahrenheit - 32) * 5 / 9;
                result = Math.Round(result, 3);
                SaveHistory($"{fahrenheit} °F -> {result} °C");
                return result;
            }
            else return 0;
        }
        public double ArshToMeters(double arsh)
        {
            if (arsh >= 0)
            {
                double result = (arsh * 0.7112);
                result = Math.Round(result, 3);
                SaveHistory($"{arsh} аршин -> {result} метров");
                return result;
            }
            else return 0;
        }
        public double MetersToArsh(double metr)
        {
            if (metr >= 0)
            {
                double result = (metr / 0.7112);
                result = Math.Round(result, 3);
                SaveHistory($"{metr} аршин -> {result} метров");
                return result;
            }
            else
            {
                return 0;
            }

        }
        public double KilogramsToZoltnik(double kg)
        {
            if (kg >= 0)
            {
                double result = kg * 234.4255;
                result = Math.Round(result, 3);
                SaveHistory($"{kg} кг -> {result} золотник");
                return result;
            }
            else return 0;
        }
        public double ZolotnikToKilograms(double zolotnik)
        {
            if (zolotnik >= 0)
            {
                double result = zolotnik / 234.4255;
                result = Math.Round(result, 3);
                SaveHistory($"{zolotnik} золотник -> {result} кг");
                return result;
            }
            else return 0;
        }
        public void SaveHistory(string record)
        {
            History.Add(record);
        }
        public List<string> GetHistory()
        {
            return new List<string>(History);
        }
        public void ClearHistory()
        {
            History.Clear();
        }
    }
}
