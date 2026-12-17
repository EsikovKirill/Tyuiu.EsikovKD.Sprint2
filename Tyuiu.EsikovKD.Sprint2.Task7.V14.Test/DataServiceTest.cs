using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task7.V14.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task7.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckDotInShadedAreaValid()
        {
            DataService ds = new DataService();
            Assert.AreEqual(true, ds.CheckDotInShadedArea(0.5, 0.5));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(0.2, -0.6));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(-0.2, 0.6));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(-0.6, 0.2));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(-0.2, -0.6));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(2.0, 0.0));
        }
    }
}