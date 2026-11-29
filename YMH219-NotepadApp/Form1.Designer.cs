namespace YMH219_NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstNotlar = new ListBox();
            txtBaslik = new TextBox();
            rtbIcerik = new RichTextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTxtAktar = new Button();
            SuspendLayout();
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(12, 25);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(541, 740);
            lstNotlar.TabIndex = 0;
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(844, 25);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(264, 39);
            txtBaslik.TabIndex = 1;
            // 
            // rtbIcerik
            // 
            rtbIcerik.Location = new Point(617, 70);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(672, 608);
            rtbIcerik.TabIndex = 2;
            rtbIcerik.Text = "";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(519, 944);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(86, 32);
            lblTarih.TabIndex = 3;
            lblTarih.Text = "Tarih: -";
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(156, 871);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(223, 46);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni / Temizle";
            btnYeni.UseVisualStyleBackColor = true;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(394, 871);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(150, 46);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Not Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(564, 871);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(150, 46);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(732, 871);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(150, 46);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTxtAktar
            // 
            btnTxtAktar.Location = new Point(898, 871);
            btnTxtAktar.Name = "btnTxtAktar";
            btnTxtAktar.Size = new Size(220, 46);
            btnTxtAktar.TabIndex = 8;
            btnTxtAktar.Text = ".TXT Olarak Aktar";
            btnTxtAktar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1301, 985);
            Controls.Add(btnTxtAktar);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(btnYeni);
            Controls.Add(lblTarih);
            Controls.Add(rtbIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lstNotlar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstNotlar;
        private TextBox txtBaslik;
        private RichTextBox rtbIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTxtAktar;
    }
}
