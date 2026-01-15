using System;

namespace OtobusBiletSatis.Models
{
    public class Sefer
    {
        public string Nereden { get; set; }
        public string Nereye { get; set; }
        public DateTime Tarih { get; set; }
        public decimal Fiyat { get; set; }
        public Otobus Otobus { get; set; }

        public string SeferBilgiGetir()
        {
            return $"{Nereden} → {Nereye} | {Tarih:g} | {Fiyat} TL";
        }
    }
}
