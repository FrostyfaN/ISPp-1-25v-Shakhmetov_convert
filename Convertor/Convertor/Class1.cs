namespace Convertor
{
    public class Convert
    {
        private List<string> History = new List<string>();

        public double CelsiusToFahrenheit (double celsius)
        {
            double result = (celsius * 9 / 5) + 32;
            SaveHistory($"{celsius} °C -> {result} °F");
            return result;
        }
        public double FahrenheitToCelsius(double fahrenheit)
        {
            double result = (fahrenheit - 32) * 5 / 9;
            SaveHistory($"{fahrenheit} °F -> {result} °C");
            return result;
        }
        public double ArshToMeters(double arsh)
        {
            double result = (arsh * 0.7112);
            SaveHistory($"{arsh} аршин -> {result} метров");
            return result;
        }
        public double MetersToArsh(double metr)
        {
            double result = (metr / 0.7112);
            SaveHistory($"{metr} аршин -> {result} метров");
            return result;
        }
        public double KilogramsToZoltnik(double kg)
        {
            double result = kg * 234.4255;
            SaveHistory($"{kg} кг -> {result} золотник");
            return result;
        }
        public double ZolotnikToKilograms(double zolotnik)
        {
            double result = zolotnik / 234.4255;
            SaveHistory($"{zolotnik} золотник -> {result} кг");
            return result;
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
