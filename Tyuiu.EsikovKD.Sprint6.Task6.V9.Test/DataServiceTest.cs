using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.EsikovKD.Sprint6.Task6.V9.Lib;
namespace Tyuiu.EsikovKD.Sprint6.Task6.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(AppContext.BaseDirectory, "DataFiles", "InPutDataFileTask6V9.txt");
            string res = ds.CollectTextFromFile(path);
            string wait = "DvbkNN MPO GEzUiEPbamDblZ jKVWBlKg QzObVnRejHHXCeP";
            Assert.AreEqual(wait, res);
        }
    }
}
