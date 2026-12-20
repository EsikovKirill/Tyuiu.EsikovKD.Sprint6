using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint6.Task5.V23.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task5.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "DataFiles", "InPutDataFileTask5V23.txt");
            double[] res = ds.LoadFromDataFile(path);
            double[] wait = { -17, -14.32, -7.84, -1.57, -3.64, -13.26, -8.91, -17.77, -9, -1.49, -7 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
