namespace PomodoroAsistani
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnDuraklat = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.btnMod = new System.Windows.Forms.Button();
            this.btnGorevEkle = new System.Windows.Forms.Button();
            this.txtGorev = new System.Windows.Forms.TextBox();
            this.timerPomodoro = new System.Windows.Forms.Timer(this.components);
            this.clbGorevler = new System.Windows.Forms.CheckedListBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblTamamlanan = new System.Windows.Forms.Label();
            this.pbSure = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(171, 59);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(153, 25);
            this.lblDurum.TabIndex = 0;
            this.lblDurum.Text = "Çalışma Zamanı";
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSure.ForeColor = System.Drawing.Color.White;
            this.lblSure.Location = new System.Drawing.Point(92, 124);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(332, 126);
            this.lblSure.TabIndex = 1;
            this.lblSure.Text = "25:00";
            // 
            // btnBaslat
            // 
            this.btnBaslat.BackColor = System.Drawing.Color.IndianRed;
            this.btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaslat.Location = new System.Drawing.Point(96, 305);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(151, 42);
            this.btnBaslat.TabIndex = 2;
            this.btnBaslat.Text = "Başlat";
            this.btnBaslat.UseVisualStyleBackColor = false;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // btnDuraklat
            // 
            this.btnDuraklat.BackColor = System.Drawing.Color.IndianRed;
            this.btnDuraklat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuraklat.Location = new System.Drawing.Point(266, 305);
            this.btnDuraklat.Name = "btnDuraklat";
            this.btnDuraklat.Size = new System.Drawing.Size(158, 42);
            this.btnDuraklat.TabIndex = 3;
            this.btnDuraklat.Text = "Duraklat";
            this.btnDuraklat.UseVisualStyleBackColor = false;
            this.btnDuraklat.Click += new System.EventHandler(this.btnDuraklat_Click);
            // 
            // btnSifirla
            // 
            this.btnSifirla.BackColor = System.Drawing.Color.IndianRed;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Location = new System.Drawing.Point(266, 386);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(158, 42);
            this.btnSifirla.TabIndex = 4;
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);
            // 
            // btnMod
            // 
            this.btnMod.BackColor = System.Drawing.Color.IndianRed;
            this.btnMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMod.Location = new System.Drawing.Point(96, 386);
            this.btnMod.Name = "btnMod";
            this.btnMod.Size = new System.Drawing.Size(148, 41);
            this.btnMod.TabIndex = 5;
            this.btnMod.Text = "Mola (05:00)";
            this.btnMod.UseVisualStyleBackColor = false;
            this.btnMod.Click += new System.EventHandler(this.btnMod_Click);
            // 
            // btnGorevEkle
            // 
            this.btnGorevEkle.BackColor = System.Drawing.Color.IndianRed;
            this.btnGorevEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGorevEkle.Location = new System.Drawing.Point(953, 24);
            this.btnGorevEkle.Name = "btnGorevEkle";
            this.btnGorevEkle.Size = new System.Drawing.Size(88, 51);
            this.btnGorevEkle.TabIndex = 6;
            this.btnGorevEkle.Text = "Ekle";
            this.btnGorevEkle.UseVisualStyleBackColor = false;
            this.btnGorevEkle.Click += new System.EventHandler(this.btnGorevEkle_Click);
            // 
            // txtGorev
            // 
            this.txtGorev.BackColor = System.Drawing.Color.IndianRed;
            this.txtGorev.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGorev.Location = new System.Drawing.Point(593, 24);
            this.txtGorev.Multiline = true;
            this.txtGorev.Name = "txtGorev";
            this.txtGorev.Size = new System.Drawing.Size(334, 105);
            this.txtGorev.TabIndex = 7;
            this.txtGorev.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGorev_KeyDown);
            // 
            // timerPomodoro
            // 
            this.timerPomodoro.Interval = 1000;
            this.timerPomodoro.Tick += new System.EventHandler(this.timerPomodoro_Tick);
            // 
            // clbGorevler
            // 
            this.clbGorevler.BackColor = System.Drawing.Color.IndianRed;
            this.clbGorevler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbGorevler.FormattingEnabled = true;
            this.clbGorevler.Location = new System.Drawing.Point(593, 155);
            this.clbGorevler.Name = "clbGorevler";
            this.clbGorevler.Size = new System.Drawing.Size(446, 338);
            this.clbGorevler.TabIndex = 8;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.Black;
            this.btnSil.Location = new System.Drawing.Point(953, 81);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(87, 48);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // lblTamamlanan
            // 
            this.lblTamamlanan.BackColor = System.Drawing.Color.IndianRed;
            this.lblTamamlanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTamamlanan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTamamlanan.ForeColor = System.Drawing.Color.Black;
            this.lblTamamlanan.Location = new System.Drawing.Point(158, 457);
            this.lblTamamlanan.Name = "lblTamamlanan";
            this.lblTamamlanan.Size = new System.Drawing.Size(200, 36);
            this.lblTamamlanan.TabIndex = 10;
            this.lblTamamlanan.Text = "Tamamlanan: 0";
            this.lblTamamlanan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbSure
            // 
            this.pbSure.Location = new System.Drawing.Point(176, 254);
            this.pbSure.Maximum = 1500;
            this.pbSure.Name = "pbSure";
            this.pbSure.Size = new System.Drawing.Size(148, 23);
            this.pbSure.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1073, 578);
            this.Controls.Add(this.pbSure);
            this.Controls.Add(this.lblTamamlanan);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.clbGorevler);
            this.Controls.Add(this.txtGorev);
            this.Controls.Add(this.btnGorevEkle);
            this.Controls.Add(this.btnMod);
            this.Controls.Add(this.btnSifirla);
            this.Controls.Add(this.btnDuraklat);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblDurum);
            this.Name = "Form1";
            this.Text = "Pomodoro Odaklanma Asistanı";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Button btnMod;
        private System.Windows.Forms.Button btnGorevEkle;
        private System.Windows.Forms.TextBox txtGorev;
        private System.Windows.Forms.Timer timerPomodoro;
        private System.Windows.Forms.CheckedListBox clbGorevler;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblTamamlanan;
        private System.Windows.Forms.ProgressBar pbSure;
    }
}

