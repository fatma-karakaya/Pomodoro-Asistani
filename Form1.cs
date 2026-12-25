using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace PomodoroAsistani
{
    public partial class Form1 : Form
    {
        int kalanSaniye = 1500;
        bool molaModu = false;
        int tamamlananTur = 0;
        string dosyaYolu = "gorevler.txt";
        public Form1()
        {
            InitializeComponent();
        }
        void SureyiGuncelle()
        {
            int dakika = kalanSaniye / 60;
            int saniye = kalanSaniye % 60;
            lblSure.Text = $"{dakika:D2}:{saniye:D2}";
            int gecenSaniye = pbSure.Maximum - kalanSaniye;
            if (gecenSaniye >= 0 && gecenSaniye <= pbSure.Maximum)
            {
                pbSure.Value = gecenSaniye;
            }
        }
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            timerPomodoro.Start();
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            timerPomodoro.Stop();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            timerPomodoro.Stop();
            if (molaModu)
            {
                kalanSaniye = 300;
            }
            else
            {
                kalanSaniye = 1500;
            }
            
            pbSure.Maximum = molaModu ? 300 : 1500;
            pbSure.Value = 0;
            SureyiGuncelle();
        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            timerPomodoro.Stop();
            molaModu = !molaModu;

            if (molaModu)
            {
                kalanSaniye = 300;
                lblDurum.Text = "Mola Zamanı";
                btnMod.Text = "Çalışma (25:00)";
            }
            else
            {
                kalanSaniye = 1500;
                lblDurum.Text = "Çalışma Zamanı";
                btnMod.Text = "Mola (05:00)";
            }
            pbSure.Maximum = molaModu ? 300 : 1500;
            pbSure.Value = 0;
            SureyiGuncelle();
        }

        private void btnGorevEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtGorev.Text))
            {
                clbGorevler.Items.Add(txtGorev.Text.Trim());
                txtGorev.Clear();
                txtGorev.Focus();
            }
        }

        private void timerPomodoro_Tick(object sender, EventArgs e)
        {
            if (kalanSaniye > 0)
            {
                kalanSaniye--;
                SureyiGuncelle();
            }
            else
            {
                timerPomodoro.Stop();
                if (!molaModu)
                {
                    tamamlananTur++;
                    lblTamamlanan.Text = $"Tamamlanan: {tamamlananTur}";
                }
                SystemSounds.Beep.Play();
                MessageBox.Show("Süre doldu!", "Pomodoro Asistanı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtGorev_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGorevEkle.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (clbGorevler.SelectedIndex != -1)
            {
                clbGorevler.Items.RemoveAt(clbGorevler.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için listeden bir görev seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(dosyaYolu))
            {
                string[] satirlar = File.ReadAllLines(dosyaYolu);
                clbGorevler.Items.AddRange(satirlar);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            string[] gorevler = new string[clbGorevler.Items.Count];
            for (int i = 0; i < clbGorevler.Items.Count; i++)
            {
                gorevler[i] = clbGorevler.Items[i].ToString();
            }
            File.WriteAllLines(dosyaYolu, gorevler);
        }
    }
}
