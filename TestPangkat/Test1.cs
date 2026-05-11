using Microsoft.VisualStudio.TestTools.UnitTesting;
using modul12_103082430003;

namespace ProjectPangkat.Tests
{
    [TestClass]
    public class PangkatTests
    {
        // GANTI TIPE DATA MENJADI 'Perpangkatan'
        private Perpangkatan logic;

        [TestInitialize]
        public void Setup()
        {
            // Inisialisasi class logika langsung
            logic = new Perpangkatan();
        }

        [TestMethod]
        public void Test_Kalkulasi_Normal()
        {
            // Penggunaan tetap sama
            Assert.AreEqual(8, logic.CariNilaiPangkat(2, 3));
        }

        [TestMethod]
        public void Test_Aturan_Nol_Dan_Negatif()
        {
            Assert.AreEqual(1, logic.CariNilaiPangkat(5, 0)); // Aturan i
            Assert.AreEqual(-1, logic.CariNilaiPangkat(5, -1)); // Aturan ii
        }

        [TestMethod]
        public void Test_Aturan_Limit_Dan_Overflow()
        {
            Assert.AreEqual(-2, logic.CariNilaiPangkat(101, 2)); // Aturan iii
            Assert.AreEqual(-3, logic.CariNilaiPangkat(100, 10)); // Aturan iv
        }
    }
}