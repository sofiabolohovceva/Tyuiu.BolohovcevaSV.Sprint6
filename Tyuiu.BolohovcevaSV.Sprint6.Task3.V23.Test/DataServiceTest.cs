using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BolohovcevaSV.Sprint6.Task3.V23.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task3.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void Calculate()
        {
            int[,] matrix =
            {
                { 0, -19, 25, 34, 0 },
                { -19, -16, 1, -5, 34 },
                { 1, 13, -5, -17, -5 },
                { 3, -9, -15, -1, 0 },
                { 1, 20, 15, -5, 31 }
            };

            int[,] wait = {{ 0, -19, 25, 34, 0 },
                           { -19, -16, 1, -5, 34 },
                           { 1, -9, -5, -17, -5 },
                           { 3, 13, -15, -1, 0 },
                           { 1, 20, 15, -5, 31 }};

            DataService ds = new DataService();
            int[,] res = ds.Calculate(matrix);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}