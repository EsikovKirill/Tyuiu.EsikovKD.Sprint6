using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint6.Task1.V20.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task1.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { -27.22, -22.25, -16.66, -11.04, -6.13, -3, 4.84, 8.86, 14.43, 20.18, 25.24 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
