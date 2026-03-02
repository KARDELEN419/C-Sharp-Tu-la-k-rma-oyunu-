using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace K
{
    public partial class Form1 : Form
    {
        // Oyun Durumu Değişkenleri
        private bool solaGit, sagaGit;
        private bool oyunAktif = false;
        private int skor = 0;
        private int kirilanTuglaSayisi = 0;

        // Fizik ve Hız Değişkenleri (Başlangıç Hızları)
        private int raketHizi = 12;
        private int topHizX = 8;
        private int topHizY = -8;

        // Objeler
        private List<PictureBox> tuglalar = new List<PictureBox>();

        public Form1()
        {
            InitializeComponent();
            OyunTahtasiniHazirla();
        }

        private void OyunTahtasiniHazirla()
        {
            lblMesaj.Text = "BAŞLAMAK İÇİN 'BOŞLUK' TUŞUNA BASIN";
            lblMesaj.ForeColor = Color.White;
            lblMesaj.Visible = true;
            gameTimer.Start();
        }

        private void OyunuSifirla()
        {
            skor = 0;
            kirilanTuglaSayisi = 0;
            lblSkor.Text = "Skor: 0";
            lblMesaj.Visible = false;

            // Tuşları ve Hızları Başlangıç Ayarlarına Döndür
            solaGit = false;
            sagaGit = false;
            raketHizi = 12;
            topHizX = 8;
            topHizY = -8;

            // Top ve Raketi Merkeze Al
            raket.Left = (this.ClientSize.Width - raket.Width) / 2;
            top.Left = (this.ClientSize.Width - top.Width) / 2;
            top.Top = raket.Top - 25;

            TuglalariOlustur();

            oyunAktif = true;
        }

        private void TuglalariOlustur()
        {
            // Eski tuğlaları temizle
            foreach (PictureBox t in tuglalar)
            {
                this.Controls.Remove(t);
            }
            tuglalar.Clear();

            int satirSayisi = 4;
            int sutunSayisi = 8;

            Color[] renkler = { Color.SlateGray, Color.Tomato, Color.MediumSeaGreen, Color.CornflowerBlue };

            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    PictureBox tugla = new PictureBox
                    {
                        Height = 25,
                        Width = 80,
                        BackColor = renkler[i],
                        Location = new Point(25 + (j * 90), 60 + (i * 35)),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    // En üst satırı (0. satır) zırhlı yap (2 vuruş istesin)
                    if (i == 0)
                    {
                        tugla.Tag = "2"; // 2 canı var
                    }
                    else
                    {
                        tugla.Tag = "1"; // 1 canı var
                    }

                    this.Controls.Add(tugla);
                    tuglalar.Add(tugla);
                }
            }
        }

        private void OyunDongusu(object sender, EventArgs e)
        {
            if (!oyunAktif) return;

            // Raket Hareketi
            if (solaGit && raket.Left > 0)
                raket.Left -= raketHizi;
            if (sagaGit && raket.Right < this.ClientSize.Width)
                raket.Left += raketHizi;

            // Top Hareketi
            top.Left += topHizX;
            top.Top += topHizY;

            // Duvarlardan Sekme
            if (top.Left <= 0 || top.Right >= this.ClientSize.Width)
                topHizX = -topHizX;
            if (top.Top <= 0)
                topHizY = -topHizY;

            // Raketten Sekme
            if (top.Bounds.IntersectsWith(raket.Bounds))
            {
                top.Top = raket.Top - top.Height;
                topHizY = -topHizY;

                int raketOrta = raket.Left + (raket.Width / 2);
                int topOrta = top.Left + (top.Width / 2);

                if (topOrta < raketOrta)
                    topHizX = -Math.Abs(topHizX);
                else
                    topHizX = Math.Abs(topHizX);
            }

            // Tuğla Çarpışma ve Zırh Kontrolü
            for (int i = tuglalar.Count - 1; i >= 0; i--)
            {
                PictureBox tugla = tuglalar[i];
                if (top.Bounds.IntersectsWith(tugla.Bounds))
                {
                    topHizY = -topHizY; // Topu sektir

                    if (tugla.Tag.ToString() == "2")
                    {
                        // Zırhlı tuğla vuruldu, canını 1'e düşür ve rengini altın yap
                        tugla.Tag = "1";
                        tugla.BackColor = Color.Gold;
                        skor += 5; // Zırh kırma puanı
                    }
                    else
                    {
                        // Normal tuğla vuruldu, tamamen yok et
                        this.Controls.Remove(tugla);
                        tuglalar.RemoveAt(i);
                        skor += 10;
                        kirilanTuglaSayisi++;

                        // Hızlanma Mekaniği: Her 8 tuğla kırıldığında hızı artır
                        if (kirilanTuglaSayisi % 8 == 0)
                        {
                            topHizX += Math.Sign(topHizX) * 1;
                            topHizY += Math.Sign(topHizY) * 1;
                            raketHizi += 1; // Raket de hızlansın ki oyuncu yetişebilsin
                        }
                    }

                    lblSkor.Text = $"Skor: {skor}";

                    // Galibiyet Kontrolü
                    if (tuglalar.Count == 0)
                    {
                        OyunuBitir($"TEBRİKLER, KAZANDIN!\nToplam Skorun: {skor}\nYeniden oynamak için BOŞLUK tuşuna bas.", Color.MediumSeaGreen);
                    }
                    break;
                }
            }

            // Topun Yere Düşmesi (Kaybetme)
            if (top.Top >= this.ClientSize.Height)
            {
                OyunuBitir($"OYUN BİTTİ!\nSkorun: {skor}\nYeniden oynamak için BOŞLUK tuşuna bas.", Color.Tomato);
            }
        }

        private void OyunuBitir(string mesaj, Color renk)
        {
            oyunAktif = false;
            lblMesaj.Text = mesaj;
            lblMesaj.ForeColor = renk;
            lblMesaj.Visible = true;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) solaGit = true;
            if (e.KeyCode == Keys.Right) sagaGit = true;

            if (e.KeyCode == Keys.Space && !oyunAktif)
            {
                OyunuSifirla();
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) solaGit = false;
            if (e.KeyCode == Keys.Right) sagaGit = false;
        }
    }
}