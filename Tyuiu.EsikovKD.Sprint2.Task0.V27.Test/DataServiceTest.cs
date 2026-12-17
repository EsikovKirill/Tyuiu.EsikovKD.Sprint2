using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint2.Task0.V27.Lib;

namespace Tyuiu.EsikovKD.Sprint2.Task0.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetCompareOperationsValid()
        {
            DataService ds = new DataService();
            bool[] res = ds.GetCompareOperations(1305, 275);
            bool[] wait = { true, false, true, false, false, true };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
