using System;
using System.Collections.Generic;
using System.Text;

namespace modul12_103082430003
{
    public class Perpangkatan
    {
        public int CariNilaiPangkat(int angka, int pangkat)
        {
            if (pangkat == 0) return 1;

            if (pangkat < 0) return -1;

            if (pangkat > 10 || angka > 100) return -2;

            try
            {
                checked
                {
                    int hasil = 1;
                    for (int i = 0; i < pangkat; i++)
                    {
                        hasil *= angka;
                    }
                    return hasil;
                }
            }
            catch (OverflowException)
            {
                return -3;
            }
        }
    }
}
