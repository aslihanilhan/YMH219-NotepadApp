using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();
        private readonly string dosyaYolu = Path.Combine(Application.StartupPath, "notlar.json");

        public Form1()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        private void OlaylariBagla()
        {
            this.Load += Form1_Load;
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            btnYeni.Click += BtnYeni_Click;
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTxtAktar.Click += BtnTxtAktar_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NotlariYukle();
            ListeyiYenile();
        }

        private void NotlariYukle()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    notlar = new List<Not>();
                    return;
                }

                string jsonVerisi = File.ReadAllText(dosyaYolu);
                notlar = JsonSerializer.Deserialize<List<Not>>(jsonVerisi) ?? new List<Not>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Notlar yüklenirken dosya bozuk veya okunamadı:\n{ex.Message}",
                                "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                notlar = new List<Not>();
            }
        }

        private void NotlariKaydet()
        {
            try
            {
                var secenekler = new JsonSerializerOptions { WriteIndented = true };
                string jsonVerisi = JsonSerializer.Serialize(notlar, secenekler);
                File.WriteAllText(dosyaYolu, jsonVerisi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Notlar kaydedilirken hata oluştu:\n{ex.Message}",
                                "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListeyiYenile()
        {
            lstNotlar.DataSource = null;
            lstNotlar.DataSource = notlar;
        }

        private void FormuTemizle()
        {
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarih.Text = "Tarih: -";
            lstNotlar.ClearSelected();
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not seciliNot)
            {
                txtBaslik.Text = seciliNot.Baslik;
                rtbIcerik.Text = seciliNot.Icerik;
                lblTarih.Text = $"Oluşturma: {seciliNot.OlusturmaTarihi:g} | Son Düzenleme: {seciliNot.DuzenlemeTarihi:g}";
            }
        }

        private void BtnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            txtBaslik.Focus();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen not için bir başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Not yeniNot = new Not
            {
                Baslik = txtBaslik.Text.Trim(),
                Icerik = rtbIcerik.Text,
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };

            notlar.Add(yeniNot);
            NotlariKaydet();
            ListeyiYenile();
            FormuTemizle();
            MessageBox.Show("Not başarıyla eklendi ve kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not seciliNot)
            {
                MessageBox.Show("Lütfen listeden güncellenecek bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Başlık boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            seciliNot.Baslik = txtBaslik.Text.Trim();
            seciliNot.Icerik = rtbIcerik.Text;
            seciliNot.DuzenlemeTarihi = DateTime.Now;

            NotlariKaydet();
            ListeyiYenile();
            MessageBox.Show("Not güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not seciliNot)
            {
                MessageBox.Show("Lütfen silmek istediğiniz notu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show($"'{seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
                                       "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                notlar.Remove(seciliNot);
                NotlariKaydet();
                ListeyiYenile();
                FormuTemizle();
            }
        }

        private void BtnTxtAktar_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not seciliNot)
            {
                MessageBox.Show("Lütfen dışa aktarmak için listeden bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"{seciliNot.Baslik}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string cikti = $"Başlık: {seciliNot.Baslik}\n" +
                                       $"Oluşturma Tarihi: {seciliNot.OlusturmaTarihi}\n" +
                                       $"Düzenleme Tarihi: {seciliNot.DuzenlemeTarihi}\n" +
                                       new string('-', 40) + "\n\n" +
                                       seciliNot.Icerik;

                        File.WriteAllText(sfd.FileName, cikti);
                        MessageBox.Show("Not .txt dosyası olarak başarıyla dışa aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya yazılırken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}