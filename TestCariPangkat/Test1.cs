using modul12_103082430003;

namespace TestCariPangkat
{
    [TestClass]
    public class PangkatTests
    {
        private Perpangkatan logic;

        [TestInitialize]
        public void Setup()
        {
            logic = new Perpangkatan();
        }

        [TestMethod]
        public void Test_Kalkulasi_Normal()
        {
            Assert.AreEqual(8, logic.CariNilaiPangkat(2, 3));
        }

        [TestMethod]
        public void Test_Aturan_Nol_Dan_Negatif()
        {
            Assert.AreEqual(1, logic.CariNilaiPangkat(5, 0));
            Assert.AreEqual(-1, logic.CariNilaiPangkat(5, -1));
        }

        [TestMethod]
        public void Test_Aturan_Limit_Dan_Overflow()
        {
            Assert.AreEqual(-2, logic.CariNilaiPangkat(101, 2));
            Assert.AreEqual(-3, logic.CariNilaiPangkat(100, 10));

        }
    }
}
