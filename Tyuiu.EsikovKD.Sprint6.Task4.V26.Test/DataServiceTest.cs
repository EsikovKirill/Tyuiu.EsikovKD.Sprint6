using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint6.Task4.V26.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task4.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { 19.81, 16.79, 13.87, 10.98, 7.94, 3, 3.23, -0.45, -3.79, -6.97, -10 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
