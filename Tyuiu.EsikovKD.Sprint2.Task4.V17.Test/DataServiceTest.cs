using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task4.V17.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task4.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            Assert.AreEqual(6.003, ds.Calculate(25.0, 1.0));
            Assert.AreEqual(7.0, ds.Calculate(2.0, 4.0));
        }
    }
}
