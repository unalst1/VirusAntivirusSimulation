namespace VirusAntivirusSimulation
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
            this.btnCreateVirus = new System.Windows.Forms.Button();
            this.btnRunAntivirus = new System.Windows.Forms.Button();
            this.btnProtectVirus = new System.Windows.Forms.Button();
            this.btnShowInfo = new System.Windows.Forms.Button();
            this.txtVirusName = new System.Windows.Forms.TextBox();
            this.txtVirusType = new System.Windows.Forms.TextBox();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblVirusCount = new System.Windows.Forms.Label();
            this.prgAntivirus = new System.Windows.Forms.ProgressBar();
            this.timerAntivirus = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDetectedCount = new System.Windows.Forms.Label();
            this.lblProtectedCount = new System.Windows.Forms.Label();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnSimulateAttack = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCreateVirus
            // 
            this.btnCreateVirus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCreateVirus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateVirus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateVirus.ForeColor = System.Drawing.Color.White;
            this.btnCreateVirus.Location = new System.Drawing.Point(30, 120);
            this.btnCreateVirus.Name = "btnCreateVirus";
            this.btnCreateVirus.Size = new System.Drawing.Size(180, 45);
            this.btnCreateVirus.TabIndex = 0;
            this.btnCreateVirus.Text = "VIRÜS OLUŞTUR";
            this.btnCreateVirus.UseVisualStyleBackColor = false;
            this.btnCreateVirus.Click += new System.EventHandler(this.btnCreateVirus_Click);
            // 
            // btnRunAntivirus
            // 
            this.btnRunAntivirus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnRunAntivirus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunAntivirus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRunAntivirus.ForeColor = System.Drawing.Color.White;
            this.btnRunAntivirus.Location = new System.Drawing.Point(30, 180);
            this.btnRunAntivirus.Name = "btnRunAntivirus";
            this.btnRunAntivirus.Size = new System.Drawing.Size(180, 45);
            this.btnRunAntivirus.TabIndex = 1;
            this.btnRunAntivirus.Text = "ANTİVİRÜS ÇALIŞTIR";
            this.btnRunAntivirus.UseVisualStyleBackColor = false;
            this.btnRunAntivirus.Click += new System.EventHandler(this.btnRunAntivirus_Click);
            // 
            // btnProtectVirus
            // 
            this.btnProtectVirus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnProtectVirus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProtectVirus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnProtectVirus.ForeColor = System.Drawing.Color.White;
            this.btnProtectVirus.Location = new System.Drawing.Point(30, 240);
            this.btnProtectVirus.Name = "btnProtectVirus";
            this.btnProtectVirus.Size = new System.Drawing.Size(180, 45);
            this.btnProtectVirus.TabIndex = 2;
            this.btnProtectVirus.Text = "VİRÜSÜ KORU";
            this.btnProtectVirus.UseVisualStyleBackColor = false;
            this.btnProtectVirus.Click += new System.EventHandler(this.btnProtectVirus_Click);
            // 
            // btnShowInfo
            // 
            this.btnShowInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnShowInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnShowInfo.ForeColor = System.Drawing.Color.White;
            this.btnShowInfo.Location = new System.Drawing.Point(30, 300);
            this.btnShowInfo.Name = "btnShowInfo";
            this.btnShowInfo.Size = new System.Drawing.Size(180, 45);
            this.btnShowInfo.TabIndex = 3;
            this.btnShowInfo.Text = "BİLGİLERİ GÖSTER";
            this.btnShowInfo.UseVisualStyleBackColor = false;
            this.btnShowInfo.Click += new System.EventHandler(this.btnShowInfo_Click);
            // 
            // txtVirusName
            // 
            this.txtVirusName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtVirusName.Location = new System.Drawing.Point(230, 130);
            this.txtVirusName.Name = "txtVirusName";
            this.txtVirusName.Size = new System.Drawing.Size(200, 23);
            this.txtVirusName.TabIndex = 4;
            this.txtVirusName.Text = "Trojan-001";
            // 
            // txtVirusType
            // 
            this.txtVirusType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtVirusType.Location = new System.Drawing.Point(230, 180);
            this.txtVirusType.Name = "txtVirusType";
            this.txtVirusType.Size = new System.Drawing.Size(200, 23);
            this.txtVirusType.TabIndex = 5;
            this.txtVirusType.Text = "Trojan";
            // 
            // lstLog
            // 
            this.lstLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstLog.ForeColor = System.Drawing.Color.Lime;
            this.lstLog.FormattingEnabled = true;
            this.lstLog.ItemHeight = 14;
            this.lstLog.Location = new System.Drawing.Point(30, 380);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(920, 172);
            this.lstLog.TabIndex = 6;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(26, 350);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(116, 17);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Durum: Bekleniyor";
            // 
            // lblVirusCount
            // 
            this.lblVirusCount.AutoSize = true;
            this.lblVirusCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblVirusCount.Location = new System.Drawing.Point(600, 250);
            this.lblVirusCount.Name = "lblVirusCount";
            this.lblVirusCount.Size = new System.Drawing.Size(98, 17);
            this.lblVirusCount.TabIndex = 8;
            this.lblVirusCount.Text = "Virüs Sayısı: 0";
            // 
            // prgAntivirus
            // 
            this.prgAntivirus.Location = new System.Drawing.Point(230, 240);
            this.prgAntivirus.Name = "prgAntivirus";
            this.prgAntivirus.Size = new System.Drawing.Size(300, 30);
            this.prgAntivirus.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgAntivirus.TabIndex = 9;
            // 
            // timerAntivirus
            // 
            this.timerAntivirus.Interval = 100;
            this.timerAntivirus.Tick += new System.EventHandler(this.timerAntivirus_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(226, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Virüs Adı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(226, 157);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Virüs Türü:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(25, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(311, 26);
            this.label3.TabIndex = 12;
            this.label3.Text = "VİRÜS - ANTİVİRÜS SİMÜLASYONU";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(980, 80);
            this.panel1.TabIndex = 13;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(30, 270);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(180, 60);
            this.panel2.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic);
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(160, 26);
            this.label4.TabIndex = 0;
            this.label4.Text = "Simülasyon Kontrolleri\r\n(Tüm işlemler güvenlidir)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(226, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 17);
            this.label5.TabIndex = 15;
            this.label5.Text = "Antivirüs Tarama İlerleme:";
            // 
            // lblDetectedCount
            // 
            this.lblDetectedCount.AutoSize = true;
            this.lblDetectedCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetectedCount.Location = new System.Drawing.Point(600, 280);
            this.lblDetectedCount.Name = "lblDetectedCount";
            this.lblDetectedCount.Size = new System.Drawing.Size(121, 17);
            this.lblDetectedCount.TabIndex = 16;
            this.lblDetectedCount.Text = "Tespit Edilen: 0/0";
            // 
            // lblProtectedCount
            // 
            this.lblProtectedCount.AutoSize = true;
            this.lblProtectedCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblProtectedCount.Location = new System.Drawing.Point(600, 310);
            this.lblProtectedCount.Name = "lblProtectedCount";
            this.lblProtectedCount.Size = new System.Drawing.Size(104, 17);
            this.lblProtectedCount.TabIndex = 17;
            this.lblProtectedCount.Text = "Korunanlar: 0/0";
            // 
            // btnClearLog
            // 
            this.btnClearLog.BackColor = System.Drawing.Color.Gray;
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearLog.ForeColor = System.Drawing.Color.White;
            this.btnClearLog.Location = new System.Drawing.Point(850, 340);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(100, 35);
            this.btnClearLog.TabIndex = 18;
            this.btnClearLog.Text = "Log Temizle";
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // btnSimulateAttack
            // 
            this.btnSimulateAttack.BackColor = System.Drawing.Color.Purple;
            this.btnSimulateAttack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimulateAttack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSimulateAttack.ForeColor = System.Drawing.Color.White;
            this.btnSimulateAttack.Location = new System.Drawing.Point(450, 130);
            this.btnSimulateAttack.Name = "btnSimulateAttack";
            this.btnSimulateAttack.Size = new System.Drawing.Size(180, 45);
            this.btnSimulateAttack.TabIndex = 19;
            this.btnSimulateAttack.Text = "SALDIRI SİMÜLASYONU";
            this.btnSimulateAttack.UseVisualStyleBackColor = false;
            this.btnSimulateAttack.Click += new System.EventHandler(this.btnSimulateAttack_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Red;
            this.pictureBox1.Location = new System.Drawing.Point(750, 100);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Green;
            this.pictureBox2.Location = new System.Drawing.Point(870, 100);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 100);
            this.pictureBox2.TabIndex = 21;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(982, 583);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnSimulateAttack);
            this.Controls.Add(this.btnClearLog);
            this.Controls.Add(this.lblProtectedCount);
            this.Controls.Add(this.lblDetectedCount);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.prgAntivirus);
            this.Controls.Add(this.lblVirusCount);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.txtVirusType);
            this.Controls.Add(this.txtVirusName);
            this.Controls.Add(this.btnShowInfo);
            this.Controls.Add(this.btnProtectVirus);
            this.Controls.Add(this.btnRunAntivirus);
            this.Controls.Add(this.btnCreateVirus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Virüs - Antivirüs Simülasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCreateVirus;
        private System.Windows.Forms.Button btnRunAntivirus;
        private System.Windows.Forms.Button btnProtectVirus;
        private System.Windows.Forms.Button btnShowInfo;
        private System.Windows.Forms.TextBox txtVirusName;
        private System.Windows.Forms.TextBox txtVirusType;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblVirusCount;
        private System.Windows.Forms.ProgressBar prgAntivirus;
        private System.Windows.Forms.Timer timerAntivirus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDetectedCount;
        private System.Windows.Forms.Label lblProtectedCount;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnSimulateAttack;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}