using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint3.Task3.V14.Lib;

namespace Tyuiu.ShatalovAE.Sprint3.Task3.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidReplaceCharInString()
        {
            DataService ds = new DataService();

            string str = "dgt ghedd bed";
            char replaceable = 'd';
            char replacement = '´';

            string res = ds.ReplaceCharInString(str, replaceable, replacement);
            string wait = "´gt ghe´´ be´";
            Assert.AreEqual(wait, res);
        }
    }
}
