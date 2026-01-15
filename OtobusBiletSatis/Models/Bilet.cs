using System;

namespace OtobusBiletSatis.Models
{
    public class Bilet
    {
        public Yolcu Yolcu { get; set; }
        public Sefer Sefer { get; set; }
        public int KoltukNo { get; set; }

        public string BiletBilgiGetir()
        {
            return
                Yolcu.BilgiGetir() + "\n" +
                $"Koltuk No: {KoltukNo}\n" +
                Sefer.SeferBilgiGetir();
        }
    }
}
