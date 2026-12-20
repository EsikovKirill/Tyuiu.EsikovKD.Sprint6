using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.EsikovKD.Sprint6.Task4.V26.Lib
{
    public class DataService : ISprint6Task4V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 0.5;
                double y = 0;
                if (denominator != 0)
                {
                    y = 5 - 3 * x + (1 + Math.Sin(x)) / denominator;
                }
                valueArray[index] = Math.Round(y, 2);
                index++;
            }
            return valueArray;
        }
    }
}
