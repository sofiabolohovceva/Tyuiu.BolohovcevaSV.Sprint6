using System;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint6.Task7.V24.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task7.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.GetTempFileName();

            File.WriteAllText(path, "2,3,4\n5,6,7\n8,9,10");

            DataService ds = new DataService();

            int[,] res = ds.GetMatrix(path);

            int[,] wait = {
                { 2, 3, 4 },
                { 5, 1, 7 },
                { 8, 9, 10 }
            };

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Assert.AreEqual(wait[i, j], res[i, j]);
                }
            }

            File.Delete(path);
        }
    }
}