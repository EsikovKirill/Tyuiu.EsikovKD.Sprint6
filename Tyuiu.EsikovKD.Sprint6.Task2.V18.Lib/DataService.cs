using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.EsikovKD.Sprint6.Task2.V18.Lib
{
    public class DataService : ISprint6Task2V18
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 4 * x - 0.5;
                double y = 0;
                if (denominator != 0)
                {
                    y = 3 * Math.Cos(x) / denominator + Math.Sin(x) - 5 * x - 2;
                }
                valueArray[index] = Math.Round(y, 2);
                index++;
            }
            return valueArray;
        }
    }
}
