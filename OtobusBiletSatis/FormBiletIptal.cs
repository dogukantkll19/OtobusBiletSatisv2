using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OtobusBiletSatis
{
    public partial class FormBiletIptal : Form
    {
        string connectionString =
@"Server=(localdb)\MSSQLLocalDB;Database=OtobusBiletSatisDB;Trusted_Connection=True;";

        public FormBiletIptal()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void txtBiletNo_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBiletNo.Text))
            {
                txtBiletNo.Text = "Bilet numarasını girin";
                txtBiletNo.ForeColor = Color.Gray;
            }
        }
        private void txtBiletNo_Enter(object sender, EventArgs e)
        {
            if (txtBiletNo.Text == "Bilet numarasını girin")
            {
                txtBiletNo.Text = "";
                txtBiletNo.ForeColor = Color.Black;
            }
        }

        private void FormBiletIptal_Load(object sender, EventArgs e)
        {
            txtBiletNo.Text = "Bilet numarasını girin";
            txtBiletNo.ForeColor = Color.Gray;

            txtBiletNo.Font = new Font("Segoe UI", 9);
        }
        private void txtBiletNo_MouseDown(object sender, MouseEventArgs e)
        {
            if (txtBiletNo.Text == "Bilet numarasını girin")
            {
                txtBiletNo.Text = "";
                txtBiletNo.ForeColor = Color.Black;
            }
        }
        private void btnIptalEt_Click(object sender, EventArgs e)
        {
            if (txtBiletNo.Text == "" || txtBiletNo.Text == "Bilet numarasını girin")
            {
                MessageBox.Show("Lütfen bilet numarası giriniz!");
                return;
            }

            int biletNo;
            if (!int.TryParse(txtBiletNo.Text, out biletNo))
            {
                MessageBox.Show("Bilet numarası sadece rakam olmalı!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Biletler WHERE Id = @id",
                    conn
                );
                cmd.Parameters.AddWithValue("@id", biletNo);

                int sonuc = cmd.ExecuteNonQuery();

                if (sonuc > 0)
                    MessageBox.Show("🎟️ Bilet iptal edildi");
                else
                    MessageBox.Show("Bilet bulunamadı");
            }
        }

    }
}
