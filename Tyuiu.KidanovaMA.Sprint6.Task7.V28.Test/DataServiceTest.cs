using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.KidanovaMA.Sprint6.Task7.V28.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task7.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new[]
            {
                "1;2;3",
                "4;5;6",
                "7;8;9",
                "10;11;12",
                "13;14;15",
                "16;17;18",
                "13;20;21"
            });

            int[,] res = ds.GetMatrix(tempPath);
            int[,] wait = new int[,]
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 },
                { 10, 11, 12 },
                { 13, 14, 15 },
                { 16, 17, 18 },
                { 13, 0, 0 }
            };

            CollectionAssert.AreEqual(wait, res);

            File.Delete(tempPath);
        }
    }
}