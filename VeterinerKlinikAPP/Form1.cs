using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VeterinerKlinikAPP
{
    public partial class Form1 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Server =.;Database=VeterinerDB;Trusted_Connection=True;");
        void IrklarıGetir(int turID)
        {
            SqlDataAdapter daIrk = new SqlDataAdapter(
                "SELECT IrkID , IrkAdi FROM Irklar WHERE TurID =@turId", baglanti);
            daIrk.SelectCommand.Parameters.AddWithValue("@turId", turID);

            DataTable dtIrk = new DataTable();
            daIrk.Fill(dtIrk);

            cmbIrk.DataSource = dtIrk;
            cmbIrk.DisplayMember = "IrkAdi";
            cmbIrk.ValueMember = "IrkID";
        }
        void HayvanlariListele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM vw_HayvanDetayListesi", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHayvanlar.DataSource = dt;
                dgvIslemTablosu.DataSource = dt;

            } catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        void ComboboxlariDoldur()
        {
            SqlDataAdapter daTur = new SqlDataAdapter("SELECT TurID , TurAdi FROM Turler", baglanti);
            DataTable dtTur = new DataTable();
            daTur.Fill(dtTur);
            cmbTur.DataSource = dtTur;
            cmbTur.DisplayMember = "TurAdi";
            cmbTur.ValueMember = "TurID";
            if(cmbTur.SelectedValue != null && int.TryParse(cmbTur.SelectedValue.ToString() , out int ilkTurID))
            {
                IrklarıGetir(ilkTurID);
            }

           

            SqlDataAdapter daMusteri = new SqlDataAdapter("SELECT MusteriID , Ad + ' ' + Soyad AS AdSoyad FROM Musteriler", baglanti);
            DataTable dtMusteri = new DataTable();
            daMusteri.Fill(dtMusteri);
            
            cmbCinsiyet.Items.Clear();
            cmbCinsiyet.Items.Add("E");
            cmbCinsiyet.Items.Add("D");
            cmbCinsiyet.SelectedIndex = 0;

        }
        void MuayeneHayvanlariDoldur()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT h.HayvanID, h.Ad + ' (' + m.Ad + ' ' + m.Soyad + ')' AS HayvanBilgi " +
                    "FROM Hayvanlar h " +
                    "INNER JOIN Musteriler m ON h.MusteriID = m.MusteriID", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMuayeneHayvan.DisplayMember = "HayvanBilgi";
                cmbMuayeneHayvan.ValueMember = "HayvanID";
                cmbMuayeneHayvan.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Hayvan listesi yüklenemedi: " + ex.Message);
            }

            
        }
        void VeterinerleriDoldur()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT VeterinerID, Ad + ' ' + Soyad AS VeterinerAd FROM Veterinerler", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbVeteriner.DisplayMember = "VeterinerAd";
                cmbVeteriner.ValueMember = "VeterinerID";
                cmbVeteriner.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Veteriner listesi yüklenemedi: " + ex.Message);
            }
        }

        void MuayeneleriListele()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT mu.MuayeneID, h.Ad AS HayvanAdi, m.Ad + ' ' + m.Soyad AS Sahip, " +
                    "v.Ad + ' ' + v.Soyad AS Veteriner," +
                    "mu.Sikayet, mu.Teshis, mu.MuayeneTarihi, mu.Ucret " +
                    "FROM Muayeneler mu " +
                    "INNER JOIN Hayvanlar h ON mu.HayvanID = h.HayvanID " +
                    "INNER JOIN Musteriler m ON h.MusteriID = m.MusteriID " +
                    "INNER JOIN Veterinerler v ON mu.VeterinerID = v.VeterinerID " +
                    "ORDER BY mu.MuayeneTarihi DESC", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMuayeneler.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Muayeneler listelenemedi: " + ex.Message);
            }
        }
        void IlaclariListele()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IlacID, IlacAdi, Kategori, StokMiktari, BirimFiyat FROM Ilaclar ORDER BY IlacAdi ASC", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvIlaclar.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("İlaçlar listelenemedi: " + ex.Message);
            }
        }
        void KategorileriDoldur()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT DISTINCT Kategori FROM Ilaclar WHERE Kategori IS NOT NULL AND Kategori <> '' ORDER BY Kategori ASC", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKategori.DisplayMember = "Kategori";
                cmbKategori.ValueMember = "Kategori";
                cmbKategori.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Kategoriler yüklenemedi: " + ex.Message);
            }
        }
        void TedaviIlaclariDoldur()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IlacID, IlacAdi + ' (Stok: ' + CAST(StokMiktari AS NVARCHAR) + ')' AS IlacBilgi FROM Ilaclar ORDER BY IlacAdi ASC", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUygulananIlac.DisplayMember = "IlacBilgi";
                cmbUygulananIlac.ValueMember = "IlacID";
                cmbUygulananIlac.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("İlaç listesi yüklenemedi: " + ex.Message);
            }
        }
        void RandevuComboDoldur()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter daHayvan = new SqlDataAdapter(
                    "SELECT h.HayvanID, h.Ad + ' (' + m.Ad + ' ' + m.Soyad + ')' AS HayvanBilgi " +
                    "FROM Hayvanlar h INNER JOIN Musteriler m ON h.MusteriID = m.MusteriID", baglanti);
                DataTable dtHayvan = new DataTable();
                daHayvan.Fill(dtHayvan);
                cmbRandevuHayvan.DisplayMember = "HayvanBilgi";
                cmbRandevuHayvan.ValueMember = "HayvanID";
                cmbRandevuHayvan.DataSource = dtHayvan;

                SqlDataAdapter daVet = new SqlDataAdapter(
                    "SELECT VeterinerID, Ad + ' ' + Soyad AS VeterinerAd FROM Veterinerler", baglanti);
                DataTable dtVet = new DataTable();
                daVet.Fill(dtVet);
                cmbRandevuVeteriner.DisplayMember = "VeterinerAd";
                cmbRandevuVeteriner.ValueMember = "VeterinerID";
                cmbRandevuVeteriner.DataSource = dtVet;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Randevu listeleri yüklenemedi: " + ex.Message);
            }
        }

        void RandevulariListele()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT r.RandevuID, h.Ad + ' (' + m.Ad + ' ' + m.Soyad + ')' AS Hasta, " +
                    "v.Ad + ' ' + v.Soyad AS Veteriner, r.RandevuTarihi, r.RandevuNedeni, r.Durum " +
                    "FROM Randevular r " +
                    "INNER JOIN Hayvanlar h ON r.HayvanID = h.HayvanID " +
                    "INNER JOIN Musteriler m ON h.MusteriID = m.MusteriID " +
                    "INNER JOIN Veterinerler v ON r.VeterinerID = v.VeterinerID " +
                    "ORDER BY r.RandevuTarihi DESC", baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRandevular.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Randevular listelenemedi: " + ex.Message);
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HayvanlariListele();
            ComboboxlariDoldur();
            MuayeneHayvanlariDoldur();
            MuayeneleriListele();
            VeterinerleriDoldur();
            IlaclariListele();
            TedaviIlaclariDoldur();
            KategorileriDoldur();
            RandevuComboDoldur();
            RandevulariListele();
            cmbRandevuDurum.Items.Clear();
            cmbRandevuDurum.Items.AddRange(new string[] { "Bekliyor", "Tamamlandı", "İptal" });
            cmbRandevuDurum.SelectedIndex = 0; 
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbCinsiyet_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnHayvanEkle_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtCipNo.Text) || 
               string.IsNullOrWhiteSpace(txtHayvanAd.Text) ||
               string.IsNullOrWhiteSpace(txtMusteriAd.Text) ||
               string.IsNullOrWhiteSpace(txtMusteriSoyad.Text) ||
               string.IsNullOrWhiteSpace(txtMusteriTel.Text))
            {
                MessageBox.Show("Lütfen Çip No , Hayvan Adı , Sahip Adı , Soyadı ve Telefon alanlarını boş bırakmayınız!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand cmdMusteri = new SqlCommand(
                    "INSERT INTO Musteriler (Ad , Soyad , Telefon , Eposta , Adres) " +
                    "VALUES (@ad , @soyad, @tel , '' , ''); " +
                    "SELECT SCOPE_IDENTITY();", baglanti);

                cmdMusteri.Parameters.AddWithValue("@ad", txtMusteriAd.Text);
                cmdMusteri.Parameters.AddWithValue("@soyad", txtMusteriSoyad.Text);
                cmdMusteri.Parameters.AddWithValue("@tel", txtMusteriTel.Text);

                int yeniMusteriID = Convert.ToInt32(cmdMusteri.ExecuteScalar());


                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Hayvanlar(CipNo , Ad , TurID , IrkID , MusteriID , Cinsiyet , DogumTarihi)" +
                    "VALUES (@cip, @ad , @tur , @irk , @musteri , @cinsiyet , @dogum)", baglanti);
                komut.Parameters.AddWithValue("@cip", txtCipNo.Text);
                komut.Parameters.AddWithValue("@ad", txtHayvanAd.Text);
                komut.Parameters.AddWithValue("@tur", cmbTur.SelectedValue);
                komut.Parameters.AddWithValue("@irk", cmbIrk.SelectedValue);
                komut.Parameters.AddWithValue("@musteri", yeniMusteriID);
                komut.Parameters.AddWithValue("@cinsiyet", cmbCinsiyet.Text);
                komut.Parameters.AddWithValue("@dogum", dtpDogumTarihi.Value);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Kayıt başarıyla eklendi.");
                HayvanlariListele();
                MuayeneHayvanlariDoldur();

                
            }catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();

                MessageBox.Show("Kayıt ekleme hatası: " + ex.Message);
            }
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbTur.SelectedValue != null && int.TryParse(cmbTur.SelectedValue.ToString() , out int secilenTurID))
            {
                IrklarıGetir(secilenTurID);
            }
        }

        private void dgvIslemTablosu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbIrk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvIslemTablosu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz satırı seçin.");
                return;
            }

            int secilenHayvanID = Convert.ToInt32(dgvIslemTablosu.SelectedRows[0].Cells["HayvanID"].Value);

            DialogResult onay = MessageBox.Show(
                "Seçili hayvan kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    if (baglanti.State == ConnectionState.Closed)
                        baglanti.Open();

                    SqlCommand komut = new SqlCommand("DELETE FROM Hayvanlar WHERE HayvanID = @id", baglanti);
                    komut.Parameters.AddWithValue("@id", secilenHayvanID);
                    komut.ExecuteNonQuery();

                    baglanti.Close();

                    MessageBox.Show("Kayıt silindi.");
                    HayvanlariListele();
                    MuayeneHayvanlariDoldur();
                }
                catch (Exception ex)
                {
                    if (baglanti.State == ConnectionState.Open)
                        baglanti.Close();

                    MessageBox.Show("Silme hatası (Bağlı muayene/randevu olabilir): " + ex.Message);
                }
            }
        }

        private void btnKayitGüncelle_Click(object sender, EventArgs e)
        {
            if (dgvIslemTablosu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz satırı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCipNo.Text) ||
                string.IsNullOrWhiteSpace(txtHayvanAd.Text) ||
                string.IsNullOrWhiteSpace(txtMusteriAd.Text) ||
                string.IsNullOrWhiteSpace(txtMusteriSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtMusteriTel.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenHayvanID = Convert.ToInt32(dgvIslemTablosu.SelectedRows[0].Cells["HayvanID"].Value);

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                
                SqlCommand cmdBul = new SqlCommand("SELECT MusteriID FROM Hayvanlar WHERE HayvanID = @hid", baglanti);
                cmdBul.Parameters.AddWithValue("@hid", secilenHayvanID);
                int musteriID = Convert.ToInt32(cmdBul.ExecuteScalar());

                
                SqlCommand cmdMusteri = new SqlCommand(
                    "UPDATE Musteriler SET Ad = @ad, Soyad = @soyad, Telefon = @tel WHERE MusteriID = @mid", baglanti);
                cmdMusteri.Parameters.AddWithValue("@ad", txtMusteriAd.Text);
                cmdMusteri.Parameters.AddWithValue("@soyad", txtMusteriSoyad.Text);
                cmdMusteri.Parameters.AddWithValue("@tel", txtMusteriTel.Text);
                cmdMusteri.Parameters.AddWithValue("@mid", musteriID);
                cmdMusteri.ExecuteNonQuery();

                
                SqlCommand cmdHayvan = new SqlCommand(
                    "UPDATE Hayvanlar SET CipNo = @cip, Ad = @ad, TurID = @tur, IrkID = @irk, Cinsiyet = @cinsiyet, DogumTarihi = @dogum WHERE HayvanID = @hid", baglanti);
                cmdHayvan.Parameters.AddWithValue("@cip", txtCipNo.Text);
                cmdHayvan.Parameters.AddWithValue("@ad", txtHayvanAd.Text);
                cmdHayvan.Parameters.AddWithValue("@tur", cmbTur.SelectedValue);
                cmdHayvan.Parameters.AddWithValue("@irk", cmbIrk.SelectedValue);
                cmdHayvan.Parameters.AddWithValue("@cinsiyet", cmbCinsiyet.Text);
                cmdHayvan.Parameters.AddWithValue("@dogum", dtpDogumTarihi.Value);
                cmdHayvan.Parameters.AddWithValue("@hid", secilenHayvanID);
                cmdHayvan.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Kayıt başarıyla güncellendi!");
                HayvanlariListele();
                MuayeneHayvanlariDoldur();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();

                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void dgvIslemTablosu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvIslemTablosu.Rows[e.RowIndex];

                txtCipNo.Text = satir.Cells["CipNo"].Value?.ToString() ?? "";
                txtHayvanAd.Text = satir.Cells["HayvanAdi"].Value?.ToString() ?? "";

                
                string turAdi = satir.Cells["Turu"].Value?.ToString() ?? "";
                string irkAdi = satir.Cells["Irki"].Value?.ToString() ?? "";

                cmbTur.SelectedIndex = cmbTur.FindStringExact(turAdi);

                
                if (cmbTur.SelectedValue != null && int.TryParse(cmbTur.SelectedValue.ToString(), out int turID))
                {
                    IrklarıGetir(turID);
                }

                cmbIrk.SelectedIndex = cmbIrk.FindStringExact(irkAdi);
                cmbCinsiyet.Text = satir.Cells["Cinsiyet"].Value?.ToString() ?? "";

                if (satir.Cells["DogumTarihi"].Value != DBNull.Value && satir.Cells["DogumTarihi"].Value != null)
                {
                    dtpDogumTarihi.Value = Convert.ToDateTime(satir.Cells["DogumTarihi"].Value);
                }

                string adSoyad = satir.Cells["SahipAdSoyad"].Value?.ToString() ?? "";
                int sonBosluk = adSoyad.LastIndexOf(' ');
                if (sonBosluk > 0)
                {
                    txtMusteriAd.Text = adSoyad.Substring(0, sonBosluk);
                    txtMusteriSoyad.Text = adSoyad.Substring(sonBosluk + 1);
                }
                else
                {
                    txtMusteriAd.Text = adSoyad;
                    txtMusteriSoyad.Text = "";
                }

                txtMusteriTel.Text = satir.Cells["SahipTelefon"].Value?.ToString() ?? "";
            }
        }

        private void btnMuayeneEkle_Click(object sender, EventArgs e)
        {
            if (cmbMuayeneHayvan.SelectedValue == null ||
        string.IsNullOrWhiteSpace(txtSikayet.Text) ||
        string.IsNullOrWhiteSpace(txtTeshis.Text) ||
        string.IsNullOrWhiteSpace(txtUcret.Text))
            {
                MessageBox.Show("Lütfen tüm muayene bilgilerini doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtUcret.Text, out decimal ucret))
            {
                MessageBox.Show("Lütfen geçerli bir tedavi ücreti girin! (Örn: 500 veya 450,50)");
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Muayeneler (HayvanID,VeterinerID, Sikayet, Teshis, MuayeneTarihi, Ucret) " +
                    "VALUES (@hid,@vid, @sikayet, @teshis, @tarih, @ucret)", baglanti);

                komut.Parameters.AddWithValue("@hid", cmbMuayeneHayvan.SelectedValue);
                komut.Parameters.AddWithValue("@vid", cmbVeteriner.SelectedValue);
                komut.Parameters.AddWithValue("@sikayet", txtSikayet.Text);
                komut.Parameters.AddWithValue("@teshis", txtTeshis.Text);
                komut.Parameters.AddWithValue("@tarih", dtpMuayeneTarihi.Value);
                komut.Parameters.AddWithValue("@ucret", ucret);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Muayene kaydı başarıyla eklendi!");
                MuayeneleriListele();

                
                txtSikayet.Clear();
                txtTeshis.Clear();
                txtUcret.Clear();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Muayene ekleme hatası: " + ex.Message);
            }
        }

        private void btnMuayeneSil_Click(object sender, EventArgs e)
        {
            if (dgvMuayeneler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz muayene satırını seçin.");
                return;
            }

            int secilenMuayeneID = Convert.ToInt32(dgvMuayeneler.SelectedRows[0].Cells["MuayeneID"].Value);

            DialogResult onay = MessageBox.Show(
                "Seçili muayene kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    if (baglanti.State == ConnectionState.Closed)
                        baglanti.Open();

                    SqlCommand komut = new SqlCommand("DELETE FROM Muayeneler WHERE MuayeneID = @id", baglanti);
                    komut.Parameters.AddWithValue("@id", secilenMuayeneID);
                    komut.ExecuteNonQuery();

                    baglanti.Close();

                    MessageBox.Show("Muayene kaydı silindi.");
                    MuayeneleriListele();
                }
                catch (Exception ex)
                {
                    if (baglanti.State == ConnectionState.Open)
                        baglanti.Close();

                    MessageBox.Show("Silme hatası: " + ex.Message);
                }
            }
        }

        private void txtStokMiktari_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvIlaclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvIlaclar.Rows[e.RowIndex];

                txtIlacAdi.Text = satir.Cells[1].Value?.ToString() ?? "";
                cmbKategori.Text = satir.Cells[2].Value?.ToString() ?? "";
                txtStokMiktari.Text = satir.Cells[3].Value?.ToString() ?? "";
                txtBirimFiyat.Text = satir.Cells[4].Value?.ToString() ?? "";
            }
        }

        private void btnIlacEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIlacAdi.Text) ||
        !int.TryParse(txtStokMiktari.Text, out int stok) || stok < 0 ||
        !decimal.TryParse(txtBirimFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Lütfen ilaç adı, 0 veya üzeri geçerli bir stok miktarı ve birim fiyat girin!", "Eksik/Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Ilaclar (IlacAdi, Kategori, StokMiktari, BirimFiyat) " +
                    "VALUES (@ad, @kat, @stok, @fiyat)", baglanti);

                komut.Parameters.AddWithValue("@ad", txtIlacAdi.Text.Trim());
                komut.Parameters.AddWithValue("@kat", cmbKategori.Text);
                komut.Parameters.AddWithValue("@stok", stok);
                komut.Parameters.AddWithValue("@fiyat", fiyat);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("İlaç/ürün stoğa eklendi!");
                IlaclariListele();
                txtIlacAdi.Clear();
                txtStokMiktari.Clear();
                txtBirimFiyat.Clear();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        private void btnIlacGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvIlaclar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ilacı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIlacAdi.Text) ||
                !int.TryParse(txtStokMiktari.Text, out int stok) || stok < 0 ||
                !decimal.TryParse(txtBirimFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Lütfen tüm alanları doğru doldurun!", "Eksik/Hatalı Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int secilenID = Convert.ToInt32(dgvIlaclar.SelectedRows[0].Cells[0].Value);

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "UPDATE Ilaclar SET IlacAdi = @ad, Kategori = @kat, StokMiktari = @stok, BirimFiyat = @fiyat " +
                    "WHERE IlacID = @id", baglanti);

                komut.Parameters.AddWithValue("@ad", txtIlacAdi.Text.Trim());
                komut.Parameters.AddWithValue("@kat", cmbKategori.Text);
                komut.Parameters.AddWithValue("@stok", stok);
                komut.Parameters.AddWithValue("@fiyat", fiyat);
                komut.Parameters.AddWithValue("@id", secilenID);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Stok güncellendi!");
                IlaclariListele();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnIlacSil_Click(object sender, EventArgs e)
        {
            if (dgvIlaclar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ilacı seçin.");
                return;
            }

            int secilenID = Convert.ToInt32(dgvIlaclar.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("Seçili ilacı silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (baglanti.State == ConnectionState.Closed)
                        baglanti.Open();

                    SqlCommand komut = new SqlCommand("DELETE FROM Ilaclar WHERE IlacID = @id", baglanti);
                    komut.Parameters.AddWithValue("@id", secilenID);
                    komut.ExecuteNonQuery();

                    baglanti.Close();
                    MessageBox.Show("İlaç silindi.");
                    IlaclariListele();
                }
                catch (Exception ex)
                {
                    if (baglanti.State == ConnectionState.Open)
                        baglanti.Close();
                    MessageBox.Show("Silme hatası (Tedavi detayında kullanılıyor olabilir): " + ex.Message);
                }
            }
        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void btnIlacUygula_Click(object sender, EventArgs e)
        {
            if (dgvMuayeneler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce alttaki tablodan bir muayene satırı seçin!");
                return;
            }

            if (cmbUygulananIlac.SelectedValue == null || !int.TryParse(txtIlacAdet.Text, out int adet) || adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir ilaç ve 0'dan büyük bir adet girin!");
                return;
            }

            int secilenMuayeneID = Convert.ToInt32(dgvMuayeneler.SelectedRows[0].Cells[0].Value);
            int secilenIlacID = Convert.ToInt32(cmbUygulananIlac.SelectedValue);

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO TedaviDetay (MuayeneID, IlacID, Adet, UygulamaNotu) " +
                    "VALUES (@mid, @iid, @adet, N'Muayene sırasında uygulandı')", baglanti);

                komut.Parameters.AddWithValue("@mid", secilenMuayeneID);
                komut.Parameters.AddWithValue("@iid", secilenIlacID);
                komut.Parameters.AddWithValue("@adet", adet);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("İlaç muayeneye eklendi ve stoktan otomatik düşüldü!");

                
                IlaclariListele();
                TedaviIlaclariDoldur();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Stok yetersiz veya hata oluştu: " + ex.Message);
            }
        }

        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvRandevular.Rows[e.RowIndex];

                cmbRandevuHayvan.Text = satir.Cells[1].Value?.ToString() ?? "";
                cmbRandevuVeteriner.Text = satir.Cells[2].Value?.ToString() ?? "";

                if (satir.Cells[3].Value != DBNull.Value && satir.Cells[3].Value != null)
                    dtpRandevuTarihi.Value = Convert.ToDateTime(satir.Cells[3].Value);

                txtRandevuNedeni.Text = satir.Cells[4].Value?.ToString() ?? "";
                cmbRandevuDurum.Text = satir.Cells[5].Value?.ToString() ?? "Bekliyor";
            }
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            if (cmbRandevuHayvan.SelectedValue == null ||
        cmbRandevuVeteriner.SelectedValue == null ||
        string.IsNullOrWhiteSpace(txtRandevuNedeni.Text))
            {
                MessageBox.Show("Lütfen hasta, veteriner ve randevu nedenini doldurun!");
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Randevular (HayvanID, VeterinerID, RandevuTarihi, RandevuNedeni, Durum) " +
                    "VALUES (@hid, @vid, @tarih, @neden, @durum)", baglanti);

                komut.Parameters.AddWithValue("@hid", cmbRandevuHayvan.SelectedValue);
                komut.Parameters.AddWithValue("@vid", cmbRandevuVeteriner.SelectedValue);
                komut.Parameters.AddWithValue("@tarih", dtpRandevuTarihi.Value);
                komut.Parameters.AddWithValue("@neden", txtRandevuNedeni.Text.Trim());
                komut.Parameters.AddWithValue("@durum", string.IsNullOrWhiteSpace(cmbRandevuDurum.Text) ? "Bekliyor" : cmbRandevuDurum.Text);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Randevu oluşturuldu!");
                RandevulariListele();
                txtRandevuNedeni.Clear();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Randevu ekleme hatası: " + ex.Message);
            }
        }

        private void btnRandevuGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz randevuyu seçin.");
                return;
            }

            int secilenID = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells[0].Value);

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "UPDATE Randevular SET HayvanID = @hid, VeterinerID = @vid, RandevuTarihi = @tarih, " +
                    "RandevuNedeni = @neden, Durum = @durum WHERE RandevuID = @id", baglanti);

                komut.Parameters.AddWithValue("@hid", cmbRandevuHayvan.SelectedValue);
                komut.Parameters.AddWithValue("@vid", cmbRandevuVeteriner.SelectedValue);
                komut.Parameters.AddWithValue("@tarih", dtpRandevuTarihi.Value);
                komut.Parameters.AddWithValue("@neden", txtRandevuNedeni.Text.Trim());
                komut.Parameters.AddWithValue("@durum", cmbRandevuDurum.Text);
                komut.Parameters.AddWithValue("@id", secilenID);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Randevu güncellendi!");
                RandevulariListele();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnRandevuSil_Click(object sender, EventArgs e)
        {
            if (dgvRandevular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz randevuyu seçin.");
                return;
            }

            int secilenID = Convert.ToInt32(dgvRandevular.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("Seçili randevuyu silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (baglanti.State == ConnectionState.Closed)
                        baglanti.Open();

                    SqlCommand komut = new SqlCommand("DELETE FROM Randevular WHERE RandevuID = @id", baglanti);
                    komut.Parameters.AddWithValue("@id", secilenID);
                    komut.ExecuteNonQuery();

                    baglanti.Close();
                    MessageBox.Show("Randevu silindi.");
                    RandevulariListele();
                }
                catch (Exception ex)
                {
                    if (baglanti.State == ConnectionState.Open)
                        baglanti.Close();
                    MessageBox.Show("Silme hatası: " + ex.Message);
                }
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
