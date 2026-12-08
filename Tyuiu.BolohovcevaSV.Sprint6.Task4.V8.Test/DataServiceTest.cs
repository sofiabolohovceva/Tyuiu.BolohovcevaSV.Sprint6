using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BolohovcevaSV.Sprint6.Task4.V8.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task4.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction()
        {
            DataService ds = new DataService();

            int start = -5;
            int stop = 5;

            double[] wait = { -8.86, -7.19, -6.14, -4.76, -2.33, 1.00, 4.38, 0, 6.13, 7.07, 8.61 };
            CollectionAssert.AreEqual(wait, ds.GetMassFunction(start, stop));
        }
    }
}