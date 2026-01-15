using System;

namespace OtobusBiletSatis.Models
{
    public abstract class Kisi
    {
        private string ad;
        private string soyad;

        public string Ad
        {
            get { return ad; }
            set { ad = value; }
        }

        public string Soyad
        {
            get { return soyad; }
            set { soyad = value; }
        }

        // Çok biçimlilik için
        public abstract string BilgiGetir();
    }
}
