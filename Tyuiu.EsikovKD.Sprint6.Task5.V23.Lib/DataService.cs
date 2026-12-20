using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.EsikovKD.Sprint6.Task5.V23.Lib
{
    public class DataService : ISprint6Task5V23
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<double> values = new List<double>();
            foreach (string line in lines)
            {
                string text = line.Trim().Replace(',', '.');
                if (text.Length == 0)
                {
                    continue;
                }
                double value = Convert.ToDouble(text, CultureInfo.InvariantCulture);
                if (value < 0)
                {
                    values.Add(Math.Round(value, 3));
                }
            }
            return values.ToArray();
        }
    }
}
