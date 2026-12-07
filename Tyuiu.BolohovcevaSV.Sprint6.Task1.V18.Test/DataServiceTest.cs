using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BolohovcevaSV.Sprint6.Task1.V18.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task1.V18.Test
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
                70.14,
                55.21,
                41.05,
                27.96,
                15.48,
                1.00,
                -13.06,
                -28.16,
                -42.96,
                -56.77,
                -69.83
            };

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}