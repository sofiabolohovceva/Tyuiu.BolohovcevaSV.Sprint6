using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BolohovcevaSV.Sprint6.Task6.V22.Lib;
using System.IO;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task6.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            string res = ds.CollectTextFromFile(path);

            Assert.AreEqual("", res);

            File.Delete(path);
        }
    }
}