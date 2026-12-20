using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.EsikovKD.Sprint6.Task0.V1.Lib
{
    public class DataService : ISprint6Task0V1
    {
        public double Calculate(int x)
        {
            double res = 0;
            double denominator = Math.Pow(x, 3) + 2;
            if (denominator != 0)
            {
                res = x / denominator;
            }
            res = Math.Round(res, 3);
            return res;
        }
    }
}
