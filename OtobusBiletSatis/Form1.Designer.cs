namespace OtobusBiletSatis
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblTC = new System.Windows.Forms.Label();
            this.lblNereden = new System.Windows.Forms.Label();
            this.lblNereye = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.btnBiletSat = new System.Windows.Forms.Button();
            this.cmbNereye = new System.Windows.Forms.ComboBox();
            this.cmbNereden = new System.Windows.Forms.ComboBox();
            this.panelKoltuk = new System.Windows.Forms.Panel();
            this.pnlCinsiyetCard = new System.Windows.Forms.Panel();
            this.btnCinsiyetOnay = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.rbKadin = new System.Windows.Forms.RadioButton();
            this.rbErkek = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlSeferCard = new System.Windows.Forms.Panel();
            this.btnKoltukSec = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlBiletCard = new System.Windows.Forms.Panel();
            this.btnBiletIptal = new System.Windows.Forms.Button();
            this.pnlCinsiyetCard.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlSeferCard.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlBiletCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 51);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(65, 17);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Yolcu Ad :";
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(15, 85);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(85, 17);
            this.lblSoyad.TabIndex = 1;
            this.lblSoyad.Text = "Yolcu Soyad :";
            // 
            // lblTC
            // 
            this.lblTC.AutoSize = true;
            this.lblTC.Location = new System.Drawing.Point(15, 120);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(67, 17);
            this.lblTC.TabIndex = 2;
            this.lblTC.Text = "TC Kimlik :";
            // 
            // lblNereden
            // 
            this.lblNereden.AutoSize = true;
            this.lblNereden.Location = new System.Drawing.Point(15, 51);
            this.lblNereden.Name = "lblNereden";
            this.lblNereden.Size = new System.Drawing.Size(70, 17);
            this.lblNereden.TabIndex = 4;
            this.lblNereden.Text = "Nereden  :";
            // 
            // lblNereye
            // 
            this.lblNereye.AutoSize = true;
            this.lblNereye.Location = new System.Drawing.Point(15, 93);
            this.lblNereye.Name = "lblNereye";
            this.lblNereye.Size = new System.Drawing.Size(57, 17);
            this.lblNereye.TabIndex = 5;
            this.lblNereye.Text = "Nereye :";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(105, 43);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(100, 25);
            this.txtAd.TabIndex = 5;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(105, 77);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(100, 25);
            this.txtSoyad.TabIndex = 10;
            // 
            // txtTC
            // 
            this.txtTC.Location = new System.Drawing.Point(105, 117);
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(100, 25);
            this.txtTC.TabIndex = 15;
            this.txtTC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTC_KeyPress);
            // 
            // btnBiletSat
            // 
            this.btnBiletSat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnBiletSat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBiletSat.FlatAppearance.BorderSize = 0;
            this.btnBiletSat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletSat.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBiletSat.ForeColor = System.Drawing.Color.White;
            this.btnBiletSat.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBiletSat.Location = new System.Drawing.Point(8, 22);
            this.btnBiletSat.Name = "btnBiletSat";
            this.btnBiletSat.Size = new System.Drawing.Size(189, 41);
            this.btnBiletSat.TabIndex = 30;
            this.btnBiletSat.Text = "🎫 Bilet Oluştur";
            this.btnBiletSat.UseVisualStyleBackColor = false;
            this.btnBiletSat.Click += new System.EventHandler(this.btnBiletSat_Click);
            // 
            // cmbNereye
            // 
            this.cmbNereye.FormattingEnabled = true;
            this.cmbNereye.Location = new System.Drawing.Point(104, 93);
            this.cmbNereye.Name = "cmbNereye";
            this.cmbNereye.Size = new System.Drawing.Size(121, 25);
            this.cmbNereye.TabIndex = 25;
            // 
            // cmbNereden
            // 
            this.cmbNereden.FormattingEnabled = true;
            this.cmbNereden.Location = new System.Drawing.Point(104, 48);
            this.cmbNereden.Name = "cmbNereden";
            this.cmbNereden.Size = new System.Drawing.Size(121, 25);
            this.cmbNereden.TabIndex = 20;
            this.cmbNereden.SelectedIndexChanged += new System.EventHandler(this.cmbNereden_SelectedIndexChanged);
            // 
            // panelKoltuk
            // 
            this.panelKoltuk.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelKoltuk.AutoScroll = true;
            this.panelKoltuk.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelKoltuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKoltuk.Location = new System.Drawing.Point(748, 66);
            this.panelKoltuk.Name = "panelKoltuk";
            this.panelKoltuk.Size = new System.Drawing.Size(220, 341);
            this.panelKoltuk.TabIndex = 14;
            // 
            // pnlCinsiyetCard
            // 
            this.pnlCinsiyetCard.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlCinsiyetCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCinsiyetCard.Controls.Add(this.btnCinsiyetOnay);
            this.pnlCinsiyetCard.Controls.Add(this.label9);
            this.pnlCinsiyetCard.Controls.Add(this.rbKadin);
            this.pnlCinsiyetCard.Controls.Add(this.rbErkek);
            this.pnlCinsiyetCard.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.pnlCinsiyetCard.Location = new System.Drawing.Point(403, 253);
            this.pnlCinsiyetCard.Name = "pnlCinsiyetCard";
            this.pnlCinsiyetCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCinsiyetCard.Size = new System.Drawing.Size(193, 118);
            this.pnlCinsiyetCard.TabIndex = 32;
            // 
            // btnCinsiyetOnay
            // 
            this.btnCinsiyetOnay.Location = new System.Drawing.Point(15, 79);
            this.btnCinsiyetOnay.Name = "btnCinsiyetOnay";
            this.btnCinsiyetOnay.Size = new System.Drawing.Size(168, 31);
            this.btnCinsiyetOnay.TabIndex = 16;
            this.btnCinsiyetOnay.Text = "Cinsiyeti Onayla";
            this.btnCinsiyetOnay.UseVisualStyleBackColor = true;
            this.btnCinsiyetOnay.Click += new System.EventHandler(this.btnCinsiyetOnay_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.label9.Location = new System.Drawing.Point(12, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 17);
            this.label9.TabIndex = 0;
            this.label9.Text = "Cinsiyet";
            // 
            // rbKadin
            // 
            this.rbKadin.AutoSize = true;
            this.rbKadin.Location = new System.Drawing.Point(110, 41);
            this.rbKadin.Name = "rbKadin";
            this.rbKadin.Size = new System.Drawing.Size(60, 21);
            this.rbKadin.TabIndex = 1;
            this.rbKadin.TabStop = true;
            this.rbKadin.Text = "Kadın";
            this.rbKadin.UseVisualStyleBackColor = true;
            // 
            // rbErkek
            // 
            this.rbErkek.AutoSize = true;
            this.rbErkek.Location = new System.Drawing.Point(18, 41);
            this.rbErkek.Name = "rbErkek";
            this.rbErkek.Size = new System.Drawing.Size(59, 21);
            this.rbErkek.TabIndex = 0;
            this.rbErkek.TabStop = true;
            this.rbErkek.Text = "Erkek";
            this.rbErkek.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(997, 60);
            this.panel1.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(367, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(229, 25);
            this.label4.TabIndex = 0;
            this.label4.Text = "Otobüs Bilet Satış Sistemi";
            
            // 
            // pnlSeferCard
            // 
            this.pnlSeferCard.BackColor = System.Drawing.Color.White;
            this.pnlSeferCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSeferCard.Controls.Add(this.btnKoltukSec);
            this.pnlSeferCard.Controls.Add(this.cmbNereye);
            this.pnlSeferCard.Controls.Add(this.label7);
            this.pnlSeferCard.Controls.Add(this.lblNereden);
            this.pnlSeferCard.Controls.Add(this.cmbNereden);
            this.pnlSeferCard.Controls.Add(this.lblNereye);
            this.pnlSeferCard.Location = new System.Drawing.Point(35, 228);
            this.pnlSeferCard.Name = "pnlSeferCard";
            this.pnlSeferCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlSeferCard.Size = new System.Drawing.Size(245, 179);
            this.pnlSeferCard.TabIndex = 31;
            // 
            // btnKoltukSec
            // 
            this.btnKoltukSec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnKoltukSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKoltukSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKoltukSec.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKoltukSec.ForeColor = System.Drawing.Color.White;
            this.btnKoltukSec.Location = new System.Drawing.Point(59, 125);
            this.btnKoltukSec.Name = "btnKoltukSec";
            this.btnKoltukSec.Size = new System.Drawing.Size(122, 37);
            this.btnKoltukSec.TabIndex = 26;
            this.btnKoltukSec.Text = "💺Koltuk Seç";
            this.btnKoltukSec.UseVisualStyleBackColor = false;
            this.btnKoltukSec.Click += new System.EventHandler(this.btnKoltukSec_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.label7.Location = new System.Drawing.Point(6, 7);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 17);
            this.label7.TabIndex = 0;
            this.label7.Text = "Sefer Bilgileri";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.txtAd);
            this.panel2.Controls.Add(this.txtTC);
            this.panel2.Controls.Add(this.lblTC);
            this.panel2.Controls.Add(this.lblSoyad);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtSoyad);
            this.panel2.Controls.Add(this.lblAd);
            this.panel2.Location = new System.Drawing.Point(35, 66);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(12);
            this.panel2.Size = new System.Drawing.Size(245, 156);
            this.panel2.TabIndex = 31;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.label8.Location = new System.Drawing.Point(13, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 17);
            this.label8.TabIndex = 0;
            this.label8.Text = "Yolcu Bilgileri";
            // 
            // pnlBiletCard
            // 
            this.pnlBiletCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlBiletCard.Controls.Add(this.btnBiletSat);
            this.pnlBiletCard.Location = new System.Drawing.Point(379, 433);
            this.pnlBiletCard.Name = "pnlBiletCard";
            this.pnlBiletCard.Size = new System.Drawing.Size(200, 80);
            this.pnlBiletCard.TabIndex = 32;
            // 
            // btnBiletIptal
            // 
            this.btnBiletIptal.BackColor = System.Drawing.Color.OrangeRed;
            this.btnBiletIptal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBiletIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletIptal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBiletIptal.ForeColor = System.Drawing.Color.Black;
            this.btnBiletIptal.Location = new System.Drawing.Point(390, 519);
            this.btnBiletIptal.Name = "btnBiletIptal";
            this.btnBiletIptal.Size = new System.Drawing.Size(189, 41);
            this.btnBiletIptal.TabIndex = 34;
            this.btnBiletIptal.Text = "❌   Bilet İptal Et";
            this.btnBiletIptal.UseVisualStyleBackColor = false;
            this.btnBiletIptal.Click += new System.EventHandler(this.btnBiletIptal_Click);
            // 
            // Form1
            // 
            this.BackgroundImage = global::OtobusBiletSatis.Properties.Resources.ChatGPT_Image_14_Oca_2026_20_59_36;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(997, 577);
            this.Controls.Add(this.btnBiletIptal);
            this.Controls.Add(this.panelKoltuk);
            this.Controls.Add(this.pnlSeferCard);
            this.Controls.Add(this.pnlCinsiyetCard);
            this.Controls.Add(this.pnlBiletCard);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlCinsiyetCard.ResumeLayout(false);
            this.pnlCinsiyetCard.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlSeferCard.ResumeLayout(false);
            this.pnlSeferCard.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlBiletCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.Label lblNereden;
        private System.Windows.Forms.Label lblNereye;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.Button btnBiletSat;
        private System.Windows.Forms.ComboBox cmbNereye;
        private System.Windows.Forms.ComboBox cmbNereden;
        private System.Windows.Forms.Panel panelKoltuk;
        private System.Windows.Forms.RadioButton rbKadin;
        private System.Windows.Forms.RadioButton rbErkek;
        private System.Windows.Forms.Button btnCinsiyetOnay;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlSeferCard;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnlCinsiyetCard;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel pnlBiletCard;
        private System.Windows.Forms.Button btnKoltukSec;
        private System.Windows.Forms.Button btnBiletIptal;
    }
}

