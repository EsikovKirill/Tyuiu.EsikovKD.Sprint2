using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task1.V28.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task1.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetLogicOperationsValid()
        {
            DataService ds = new DataService();
            bool[] res = ds.GetLogicOperations(247, 654, 671, 671);
            bool[] wait = { true, false, true, false, true, false };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}