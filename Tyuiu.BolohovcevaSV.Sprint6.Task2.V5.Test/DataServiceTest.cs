using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BolohovcevaSV.Sprint6.Task2.V5.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task2.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] wait = new double[]
            {
                -32.26,
                -27.50,
                -22.80,
                -17.95,
                -12.97,
                -9.00,
                -0.31,
                3.77,
                8.57,
                13.42,
                18.28
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}