using OtobusBiletSatis.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace OtobusBiletSatis
{
    public partial class Form1 : Form   
    {
        Dictionary<string, (double lat, double lon)> sehirKoordinatlari =
        new Dictionary<string, (double, double)>
{
    { "Adana", (37.0000, 35.3213) },
    { "Adıyaman", (37.7648, 38.2786) },
    { "Afyonkarahisar", (38.7507, 30.5567) },
    { "Ağrı", (39.7191, 43.0503) },
    { "Amasya", (40.6499, 35.8353) },
    { "Ankara", (39.9334, 32.8597) },
    { "Antalya", (36.8969, 30.7133) },
    { "Artvin", (41.1828, 41.8183) },
    { "Aydın", (37.8560, 27.8416) },
    { "Balıkesir", (39.6484, 27.8826) },
    { "Bilecik", (40.0567, 30.0665) },
    { "Bingöl", (38.8853, 40.4980) },
    { "Bitlis", (38.3938, 42.1232) },
    { "Bolu", (40.5760, 31.5788) },
    { "Burdur", (37.4613, 30.0665) },
    { "Bursa", (40.1950, 29.0600) },
    { "Çanakkale", (40.1553, 26.4142) },
    { "Çankırı", (40.6013, 33.6134) },
    { "Çorum", (40.5489, 34.9537) },
    { "Denizli", (37.7765, 29.0864) },
    { "Diyarbakır", (37.9144, 40.2306) },
    { "Edirne", (41.6818, 26.5623) },
    { "Elazığ", (38.6810, 39.2264) },
    { "Erzincan", (39.7500, 39.5000) },
    { "Erzurum", (39.9055, 41.2658) },
    { "Eskişehir", (39.7667, 30.5256) },
    { "Gaziantep", (37.0662, 37.3833) },
    { "Giresun", (40.9128, 38.3895) },
    { "Gümüşhane", (40.4386, 39.5086) },
    { "Hakkari", (37.5833, 43.7333) },
    { "Hatay", (36.4018, 36.3498) },
    { "Isparta", (37.7648, 30.5566) },
    { "Mersin", (36.8121, 34.6415) },
    { "İstanbul", (41.0082, 28.9784) },
    { "İzmir", (38.4237, 27.1428) },
    { "Kars", (40.6013, 43.0975) },
    { "Kastamonu", (41.3887, 33.7827) },
    { "Kayseri", (38.7312, 35.4787) },
    { "Kırklareli", (41.7333, 27.2167) },
    { "Kırşehir", (39.1425, 34.1709) },
    { "Kocaeli", (40.8533, 29.8815) },
    { "Konya", (37.8746, 32.4932) },
    { "Kütahya", (39.4167, 29.9833) },
    { "Malatya", (38.3552, 38.3095) },
    { "Manisa", (38.6191, 27.4289) },
    { "Kahramanmaraş", (37.5858, 36.9371) },
    { "Mardin", (37.3212, 40.7245) },
    { "Muğla", (37.2153, 28.3636) },
    { "Muş", (38.9462, 41.7539) },
    { "Nevşehir", (38.6244, 34.7239) },
    { "Niğde", (37.9667, 34.6833) },
    { "Ordu", (40.9839, 37.8764) },
    { "Rize", (41.0201, 40.5234) },
    { "Sakarya", (40.7569, 30.3783) },
    { "Samsun", (41.2867, 36.3300) },
    { "Siirt", (37.9333, 41.9500) },
    { "Sinop", (42.0231, 35.1531) },
    { "Sivas", (39.7477, 37.0179) },
    { "Tekirdağ", (40.9780, 27.5110) },
    { "Tokat", (40.3167, 36.5500) },
    { "Trabzon", (41.0027, 39.7168) },
    { "Tunceli", (39.3074, 39.4388) },
    { "Şanlıurfa", (37.1591, 38.7969) },
    { "Uşak", (38.6823, 29.4082) },
    { "Van", (38.4891, 43.4089) },
    { "Yozgat", (39.8181, 34.8147) },
    { "Zonguldak", (41.4564, 31.7987) }
};
        double MesafeHesaplaKm(string nereden, string nereye)
        {
            var c1 = sehirKoordinatlari[nereden];
            var c2 = sehirKoordinatlari[nereye];

            double R = 6371; // Dünya yarıçapı (km)

            double dLat = DereceToRadyan(c2.lat - c1.lat);
            double dLon = DereceToRadyan(c2.lon - c1.lon);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DereceToRadyan(c1.lat)) *
                Math.Cos(DereceToRadyan(c2.lat)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double mesafe = R * c;

            // Otobüs yolu için %15 ekleyelim
            return Math.Round(mesafe * 1.15);
        }

        double DereceToRadyan(double derece)
        {
            return derece * Math.PI / 180;
        }

        void DoluKoltuklariGetir()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT KoltukNo FROM Biletler",
                    conn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    int doluKoltuk = dr.GetInt32(0);

                    foreach (Button btn in panelKoltuk.Controls)
                    {
                        if (Convert.ToInt32(btn.Tag) == doluKoltuk)
                        {
                            if ((int)btn.Tag == doluKoltuk)
                            {
                                btn.BackColor = Color.LightBlue; // veya Pink (cinsiyete göre ileride)
                                btn.ForeColor = Color.White;
                                btn.Enabled = true; // tıklanabilir kalsın (bilgi göstermek için)
                            }

                        }
                    }
                }
            }
        }

        string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=OtobusBiletSatisDB;Trusted_Connection=True;";

        
        private int FiyatHesapla(int mesafeKm)
        {
            if (mesafeKm <= 100)
                return 500;
            else if (mesafeKm <= 200)
                return 1000;
            else if (mesafeKm <= 300)
                return 1500;
            else
            {
                // 300 km üzeri için her 100 km = +500 TL
                int ekstra = (int)Math.Ceiling((mesafeKm - 300) / 100.0);
                return 1500 + (ekstra * 500);
            }
        }

        private void txtTC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                MessageBox.Show(
                    "TC Kimlik No sadece rakamlardan oluşur!",
                    "Hatalı Giriş",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                e.Handled = true;
            }
        }
        private void LabelTextBoxModern()
        {
            Label[] labels = { lblAd, lblSoyad, lblTC, lblNereden, lblNereye };

            foreach (Label lbl in labels)
            {
                lbl.ForeColor = Color.FromArgb(90, 90, 90);
                lbl.Font = new Font("Segoe UI", 9);
            }

            TextBox[] textBoxes = { txtAd, txtSoyad, txtTC };

            foreach (TextBox txt in textBoxes)
            {
                txt.Font = new Font("Segoe UI", 10);
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = Color.White;
            }

            cmbNereden.Font = new Font("Segoe UI", 10);
            cmbNereye.Font = new Font("Segoe UI", 10);
        }
        
        string[] iller = new string[]
        {
            "Adana","Adıyaman","Afyonkarahisar","Ağrı","Amasya","Ankara","Antalya","Artvin",
            "Aydın","Balıkesir","Bilecik","Bingöl","Bitlis","Bolu","Burdur","Bursa",
            "Çanakkale","Çankırı","Çorum","Denizli","Diyarbakır","Edirne","Elazığ","Erzincan",
            "Erzurum","Eskişehir","Gaziantep","Giresun","Gümüşhane","Hakkari","Hatay","Isparta",
            "Mersin","İstanbul","İzmir","Kars","Kastamonu","Kayseri","Kırklareli","Kırşehir",
            "Kocaeli","Konya","Kütahya","Malatya","Manisa","Kahramanmaraş","Mardin","Muğla",
            "Muş","Nevşehir","Niğde","Ordu","Rize","Sakarya","Samsun","Siirt","Sinop","Sivas",
            "Tekirdağ","Tokat","Trabzon","Tunceli","Şanlıurfa","Uşak","Van","Yozgat","Zonguldak",
            "Aksaray","Bayburt","Karaman","Kırıkkale","Batman","Şırnak","Bartın","Ardahan",
            "Iğdır","Yalova","Karabük","Kilis","Osmaniye","Düzce"
        };
        int secilenKoltukNo = 0;
        Button secilenKoltukBtn = null;

        Otobus otobus;
        string secilenCinsiyet = "";
        private void ModernButton(Button btn, Color normal, Color hover)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = normal;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (_, __) => btn.BackColor = hover;
            btn.MouseLeave += (_, __) => btn.BackColor = normal;
        }

        public Form1()
        {
            InitializeComponent();
        }

        void KoltuklariOlustur()
        {
             panelKoltuk.Controls.Clear();

            int koltukNo = 1;
            int btnSize = 40;
            int bosluk = 8;

            for (int i = 0; i < 5; i++) // 5 sıra
            {
                for (int j = 0; j < 4; j++) // 4 kolon
                {
                    Button btn = new Button();
                    btn.Width = btnSize;
                    btn.Height = btnSize;
                    btn.Left = 10 + (j * (btnSize + bosluk));
                    btn.Top = 10 + (i * (btnSize + bosluk));
                    btn.Text = koltukNo.ToString();
                    btn.Tag = koltukNo;
                    btn.BackColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Cursor = Cursors.Hand;

                    btn.Click += Koltuk_Click;

                    panelKoltuk.Controls.Add(btn);
                    koltukNo++;
                }
            }
        }


        void Koltuk_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            // SATILMIŞ KOLTUK → bilgi göster
            if (btn.BackColor == Color.LightBlue || btn.BackColor == Color.Pink)
            {
                SatilanBiletBilgisiGoster(btn);
                return;
            }

            // BOŞ KOLTUK
            secilenKoltukNo = (int)btn.Tag;
            secilenKoltukBtn = btn;
            pnlCinsiyetCard.Visible = true;
        }



        void SatilanBiletBilgisiGoster(Button btn)
        {
            MessageBox.Show(
                "Bu Koltuk Doludur",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }









        // 🔹 Nereden seçilince Nereye güncelle
        private void cmbNereden_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbNereye.Items.Clear();
            cmbNereye.Items.AddRange(iller);
            cmbNereye.Items.Remove(cmbNereden.SelectedItem);
        }



        // 🔹 Form açılış
        private void Form1_Load(object sender, EventArgs e)
        {
            panelKoltuk.Visible = false;
            KoltuklariOlustur();
            DoluKoltuklariGetir();
            // 🎨 Form arkaplan
            this.BackColor = Color.FromArgb(245, 247, 250);

            // 🔘 Modern butonlar
            ModernButton(btnBiletSat,
                Color.FromArgb(13, 110, 253),
                Color.FromArgb(11, 94, 215));

            ModernButton(btnCinsiyetOnay,
                Color.FromArgb(32, 201, 151),
                Color.FromArgb(25, 135, 84));

            // 🧼 Label + TextBox modern
            LabelTextBoxModern();

            pnlCinsiyetCard.Visible = false;

            otobus = new Otobus(20)
            {
                Plaka = "34 ABC 123"
            };

            cmbNereden.Items.AddRange(iller);
            cmbNereye.Items.AddRange(iller);
            txtTC.MaxLength = 11;
                       
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("SQL bağlantısı başarılı 🎉");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL bağlantı hatası:\n" + ex.Message);
            }

        }









        // 🔹 Bilet Sat
        private void btnBiletSat_Click(object sender, EventArgs e)
        {
            int yolcuId = 0;
             
            if (txtTC.Text.Length != 11)
            {
                MessageBox.Show(
                    "TC Kimlik No 11 haneli olmalıdır!",
                    "Hatalı TC",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;


            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
            string.IsNullOrWhiteSpace(txtSoyad.Text) ||
             string.IsNullOrWhiteSpace(txtTC.Text))
            {
                MessageBox.Show("Yolcu bilgilerini eksiksiz giriniz!");
                return;
            }

            if (cmbNereden.SelectedItem == null || cmbNereye.SelectedItem == null)
            {
                MessageBox.Show("Nereden ve Nereye seçiniz!");
                return;
            }

            if (secilenKoltukNo == 0)
            {
                MessageBox.Show("Lütfen koltuk seçiniz!");
                return;
            }


           
            int km = (int)MesafeHesaplaKm(
            cmbNereden.Text,
            cmbNereye.Text
             );
            int fiyat = FiyatHesapla(km);
            

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 🔹 Yolcu ekle
                SqlCommand yolcuCmd = new SqlCommand(
                    "INSERT INTO Yolcular (Ad, Soyad, TC) OUTPUT INSERTED.Id VALUES (@Ad,@Soyad,@TC)",
                    conn);

                yolcuCmd.Parameters.AddWithValue("@Ad", txtAd.Text);
                yolcuCmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                yolcuCmd.Parameters.AddWithValue("@TC", txtTC.Text);

                yolcuId = (int)yolcuCmd.ExecuteScalar();
            
                // 🔹 Bilet ekle
                SqlCommand biletCmd = new SqlCommand(
                    @"INSERT INTO Biletler 
                (YolcuId, KoltukNo, Nereden, Nereye, Tarih, Fiyat,Cinsiyet)
                 VALUES (@YolcuId,@KoltukNo,@Nereden,@Nereye,@Tarih,@Fiyat,@Cinsiyet,)",
                    conn);

                
                biletCmd.Parameters.AddWithValue("@Cinsiyet", secilenCinsiyet);
                biletCmd.Parameters.AddWithValue("@YolcuId", yolcuId);
                biletCmd.Parameters.AddWithValue("@KoltukNo", secilenKoltukNo);
                biletCmd.Parameters.AddWithValue("@Nereden", cmbNereden.Text);
                biletCmd.Parameters.AddWithValue("@Nereye", cmbNereye.Text);
                biletCmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                biletCmd.Parameters.AddWithValue("@Fiyat", fiyat);

                biletCmd.ExecuteNonQuery();
            }


            Sefer sefer = new Sefer
            {
                Nereden = cmbNereden.SelectedItem.ToString(),
                Nereye = cmbNereye.SelectedItem.ToString(),
                Tarih = DateTime.Now,
                Fiyat = fiyat,
                Otobus = otobus
            };

            Yolcu yolcu = new Yolcu
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                TC = txtTC.Text
            };

            Bilet bilet = new Bilet
            {
                Yolcu = yolcu,
                Sefer = sefer,
                KoltukNo = secilenKoltukNo
            };

            MessageBox.Show(
            $"🎟️ Bilet No: {yolcuId}\n\n" +
            bilet.BiletBilgiGetir() + "\n" +
            $"📏 Mesafe: {km} km\n" +
            $"💰 Bilet Tutarı: {fiyat} TL",
            "Bilet Oluşturuldu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
);



            secilenKoltukBtn.Enabled = true; 

            txtAd.Clear();
            txtSoyad.Clear();
            txtTC.Clear();
            secilenKoltukNo = 0;
            secilenKoltukBtn = null;
            secilenCinsiyet = "";

        }


        private void btnCinsiyetOnay_Click(object sender, EventArgs e)

        {
            if (secilenKoltukBtn == null)
                return;

            if (rbErkek.Checked)
            {
                secilenKoltukBtn.BackColor = Color.LightBlue;
                secilenCinsiyet = "Erkek";
            }
            else if (rbKadin.Checked)
            {
                secilenKoltukBtn.BackColor = Color.Pink;
                secilenCinsiyet = "Kadın";
            }
            else
            {
                MessageBox.Show("Cinsiyet seçiniz!");
                return;
            }

            otobus.KoltukDoldur(secilenKoltukNo);
            pnlCinsiyetCard.Visible = false;
            rbErkek.Checked = false;
            rbKadin.Checked = false;
        }
        void DoluKoltuklariGetirSeferBazli()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
                SELECT KoltukNo 
                FROM Biletler
                WHERE Nereden = @Nereden 
                AND Nereye = @Nereye", conn);

                cmd.Parameters.AddWithValue("@Nereden", cmbNereden.Text);
                cmd.Parameters.AddWithValue("@Nereye", cmbNereye.Text);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int doluKoltuk = dr.GetInt32(0);

                    foreach (Button btn in panelKoltuk.Controls)
                    {
                        if ((int)btn.Tag == doluKoltuk)
                        {
                            btn.BackColor = Color.LightBlue; // satılmış
                            btn.ForeColor = Color.White;
                        }
                    }
                }
            }
        }


        private void btnKoltukSec_Click(object sender, EventArgs e)
        {
            if (cmbNereden.SelectedItem == null || cmbNereye.SelectedItem == null)
            {
                MessageBox.Show("Önce Nereden ve Nereye seçiniz!");
                return;
            }

            panelKoltuk.Visible = true;

            KoltuklariOlustur();
            DoluKoltuklariGetirSeferBazli();
        }

       

        

       

        private void btnBiletIptal_Click(object sender, EventArgs e)
        {
            FormBiletIptal frm = new FormBiletIptal();
            frm.ShowDialog();

        }
    }
}
