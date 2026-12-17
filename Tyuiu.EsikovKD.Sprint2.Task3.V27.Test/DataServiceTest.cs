using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task3.V27.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task3.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            Assert.AreEqual(0.25, ds.Calculate(0.0));
            Assert.AreEqual(4.0, ds.Calculate(-1.0));
        }
    }
}