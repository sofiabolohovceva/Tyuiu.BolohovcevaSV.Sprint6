using Tyuiu.BolohovcevaSV.Sprint6.Task0.V4.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task0.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckCalc()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(1);
            double wait = 5.5;
            Assert.AreEqual(wait, res);
        }
    }
}
