using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task5.V8.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task5.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckFindDateOfPreviousDayValid()
        {
            DataService ds = new DataService();
            Assert.AreEqual("28.02", ds.FindDateOfPreviousDay(3, 1));
            Assert.AreEqual("14.05", ds.FindDateOfPreviousDay(5, 15));
        }
    }
}