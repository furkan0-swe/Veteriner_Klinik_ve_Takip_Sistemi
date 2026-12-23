using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VeterinerKlinikAPP
{
    public partial class GirisForm : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Server =.;Database=VeterinerDB;Trusted_Connection=True;");
        public GirisForm()
        {
            InitializeComponent();
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                 "SELECT COUNT(*) FROM Kullanicilar " +
                 "WHERE KullaniciAdi = @kadi COLLATE Turkish_CS_AS " +
                 "AND Sifre = @sifre COLLATE Turkish_CS_AS", baglanti);

                komut.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                int sonuc = Convert.ToInt32(komut.ExecuteScalar());
                baglanti.Close();

                if (sonuc > 0)
                {
                    Form1 anaForm = new Form1();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Giriş hatası: " + ex.Message);
            }
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSifreGoster.Checked)
                txtSifre.PasswordChar = '\0'; // Şifreyi göster
            else
                txtSifre.PasswordChar = '*';
        }
    }
}
