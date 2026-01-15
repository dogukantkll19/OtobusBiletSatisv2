using System;

namespace OtobusBiletSatis.Models
{
    public class Yolcu : Kisi
    {
        private string tc;

        public string TC
        {
            get { return tc; }
            set { tc = value; }
        }

        public override string BilgiGetir()
        {
            return $"Yolcu: {Ad} {Soyad} - TC: {TC}";
        }
    }
}
