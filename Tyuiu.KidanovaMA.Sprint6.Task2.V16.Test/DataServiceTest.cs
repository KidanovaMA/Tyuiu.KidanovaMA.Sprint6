using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KidanovaMA.Sprint6.Task2.V16.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task2.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);
            double[] wait = { -36.41, -22.07, 5.68, 16.72, 8.35, -0.5, 9.63, 16.29, 5.01, -22.4, -36.3 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}