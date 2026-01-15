using System;

namespace OtobusBiletSatis.Models
{
    public class Otobus
    {
        public string Plaka { get; set; }
        public int KoltukSayisi { get; set; }

        private bool[] koltuklar;

        public Otobus(int koltukSayisi)
        {
            KoltukSayisi = koltukSayisi;
            koltuklar = new bool[koltukSayisi];
        }

        public bool KoltukMusaitMi(int koltukNo)
        {
            return !koltuklar[koltukNo - 1];
        }

        public void KoltukDoldur(int koltukNo)
        {
            koltuklar[koltukNo - 1] = true;
        }
    }
}
