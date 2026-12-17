using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task6.V10.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task6.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckFindDateOfPreviousDayValid()
        {
            DataService ds = new DataService();
            Assert.AreEqual("28.02.2023", ds.FindDateOfPreviousDay(2023, 3, 1));
            Assert.AreEqual("31.12.2022", ds.FindDateOfPreviousDay(2023, 1, 1));
            Assert.AreEqual("14.05.2023", ds.FindDateOfPreviousDay(2023, 5, 15));
        }
    }
}