using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KidanovaMA.Sprint6.Task5.V15.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = @"InPutDataFileTask5V15.txt";

            double[] res = ds.LoadFromDataFile(path);
            double[] wait = { 3.36, 4.13 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}