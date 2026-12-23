using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.KidanovaMA.Sprint6.Task6.V23.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task6.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, "iKDOjtfsPmw JnYbSEpE SZSxXxQbANuka EzAqSCaJNt");

            string res = ds.CollectTextFromFile(tempPath);
            string wait = "iKDOjtfsPmw";

            Assert.AreEqual(wait, res);

            File.Delete(tempPath);
        }
    }
}