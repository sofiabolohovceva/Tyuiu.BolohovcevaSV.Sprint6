using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BolohovcevaSV.Sprint6.Task5.V12.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task5.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string path = Path.Combine(@"C:\Users\София\Desktop\DataSprint6", "InPutDataFileTask5V12.txt");

            var res = ds.LoadFromDataFile(path);

            Assert.IsTrue(res.Length > 0);
        }

        [TestMethod]
        public void CheckLoadFromDataFile()
        {
            string path = Path.Combine(@"C:\Users\София\Desktop\DataSprint6", "InPutDataFileTask5V12.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}
