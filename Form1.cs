using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VirusAntivirusSimulation
{
    public partial class Form1 : Form
    {
        // Virüs sınıfı
        public class Virus
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public bool IsProtected { get; set; }
            public bool IsDetected { get; set; }
            public DateTime CreationTime { get; set; }
            public int Strength { get; set; }
            public int StealthLevel { get; set; }

            private Action<string> _addLogAction;

            public Virus(string name, string type, Action<string> addLogAction)
            {
                Name = name;
                Type = type;
                IsProtected = false;
                IsDetected = false;
                CreationTime = DateTime.Now;
                _addLogAction = addLogAction;

                Random rnd = new Random();
                Strength = rnd.Next(30, 91);
                StealthLevel = rnd.Next(20, 81);
            }

            public void Infect()
            {
                _addLogAction?.Invoke($"{Name} virüsü sisteme bulaştı! (Güç: {Strength}, Gizlilik: {StealthLevel})");
            }

            public void Hide()
            {
                StealthLevel += 10;
                if (StealthLevel > 100) StealthLevel = 100;
                _addLogAction?.Invoke($"{Name} virüsü kendini gizledi! Yeni gizlilik: {StealthLevel}");
            }

            public void Strengthen()
            {
                Strength += 15;
                if (Strength > 100) Strength = 100;
                _addLogAction?.Invoke($"{Name} virüsü güçlendi! Yeni güç: {Strength}");
            }

            public override string ToString()
            {
                string protection = IsProtected ? "✓" : "✗";
                string detection = IsDetected ? "✓" : "✗";
                return $"{Name} ({Type}) | Güç: {Strength} | Gizlilik: {StealthLevel} | Koruma: {protection} | Tespit: {detection}";
            }
        }

        // Antivirüs sınıfı
        public class Antivirus
        {
            private List<Virus> viruses;
            private Random random;
            public int ScanPower { get; set; }

            private Action<string> _addLogAction;

            public Antivirus(Action<string> addLogAction)
            {
                viruses = new List<Virus>();
                random = new Random();
                ScanPower = 75;
                _addLogAction = addLogAction;
            }

            public void AddVirus(Virus virus)
            {
                viruses.Add(virus);
            }

            public void Scan()
            {
                _addLogAction?.Invoke("╔══════════════════════════════════════════════╗");
                _addLogAction?.Invoke("║    ANTİVİRÜS TARAMASI BAŞLATILDI            ║");
                _addLogAction?.Invoke("╚══════════════════════════════════════════════╝");

                int scanAttempts = 0;
                int detectedCount = 0;

                foreach (var virus in viruses)
                {
                    scanAttempts++;
                    _addLogAction?.Invoke($"\n[VIRÜS #{scanAttempts}] {virus.Name} taranıyor...");

                    if (!virus.IsProtected)
                    {
                        int detectionChance = ScanPower - (virus.StealthLevel / 2);
                        if (detectionChance < 10) detectionChance = 10;
                        if (detectionChance > 90) detectionChance = 90;

                        if (random.Next(100) < detectionChance)
                        {
                            virus.IsDetected = true;
                            detectedCount++;
                            _addLogAction?.Invoke($"   🔴 TESPİT EDİLDİ: {virus.Name}");
                            _addLogAction?.Invoke($"   ⚠️  Tespit Oranı: %{detectionChance}");
                        }
                        else
                        {
                            _addLogAction?.Invoke($"   🟢 Atlatıldı: {virus.Name}");
                            _addLogAction?.Invoke($"   ℹ️  Tespit Oranı: %{detectionChance}");
                        }
                    }
                    else
                    {
                        int detectionChance = (ScanPower / 2) - (virus.StealthLevel / 3);
                        if (detectionChance < 5) detectionChance = 5;
                        if (detectionChance > 50) detectionChance = 50;

                        if (random.Next(100) < detectionChance)
                        {
                            virus.IsDetected = true;
                            detectedCount++;
                            _addLogAction?.Invoke($"   🔴 TESPİT EDİLDİ (Korunan): {virus.Name}");
                            _addLogAction?.Invoke($"   ⚠️  Tespit Oranı: %{detectionChance}");
                        }
                        else
                        {
                            _addLogAction?.Invoke($"   🟢 Korunan virüs atlatıldı: {virus.Name}");
                            _addLogAction?.Invoke($"   ℹ️  Tespit Oranı: %{detectionChance}");
                        }
                    }

                    System.Threading.Thread.Sleep(50);
                }

                _addLogAction?.Invoke("\n╔══════════════════════════════════════════════╗");
                _addLogAction?.Invoke($"║    TARAMA TAMAMLANDI                       ║");
                _addLogAction?.Invoke($"║    Tespit Edilen: {detectedCount}/{viruses.Count}                  ║");
                _addLogAction?.Invoke($"║    Tarama Gücü: %{ScanPower}                        ║");
                _addLogAction?.Invoke("╚══════════════════════════════════════════════╝");
            }

            public int GetTotalViruses()
            {
                return viruses.Count;
            }

            public int GetDetectedViruses()
            {
                int count = 0;
                foreach (var virus in viruses)
                {
                    if (virus.IsDetected)
                    {
                        count++;
                    }
                }
                return count;
            }

            public int GetProtectedViruses()
            {
                int count = 0;
                foreach (var virus in viruses)
                {
                    if (virus.IsProtected)
                    {
                        count++;
                    }
                }
                return count;
            }

            public List<Virus> GetAllViruses()
            {
                return viruses;
            }

            public void ImproveScan()
            {
                ScanPower += 5;
                if (ScanPower > 100) ScanPower = 100;
                _addLogAction?.Invoke($"Antivirüs güncellendi! Yeni tarama gücü: %{ScanPower}");
            }
        }

        private Antivirus antivirus;
        private List<Virus> allViruses;
        private int scanProgress;
        private Random random;

        public Form1()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            antivirus = new Antivirus(AddLog);
            allViruses = new List<Virus>();
            scanProgress = 0;
            random = new Random();
            prgAntivirus.Value = 0;

            lstLog.Items.Clear();

            AddLog("╔══════════════════════════════════════════════╗");
            AddLog("║    VİRÜS-ANTİVİRÜS SİMÜLASYONU              ║");
            AddLog("║    BAŞLATILDI                               ║");
            AddLog("║    Eğitim Amaçlıdır                         ║");
            AddLog("╚══════════════════════════════════════════════╝");
            AddLog("\nTalimatlar:");
            AddLog("1. 'Virüs Oluştur' ile yeni virüs ekleyin");
            AddLog("2. 'Virüsü Koru' ile son virüsü koruyun");
            AddLog("3. 'Antivirüs Çalıştır' ile tarama yapın");
            AddLog("4. 'Saldırı Simülasyonu' ile çoklu virüs oluşturun");
            AddLog("5. 'Bilgileri Göster' ile detayları görün");
            AddLog("\n⚠️  NOT: Bu tamamen simülasyondur. Gerçek virüs");
            AddLog("    yazılımı içermez veya oluşturmaz.");
            AddLog("════════════════════════════════════════════════");
        }

        private void AddLog(string message)
        {
            if (lstLog.InvokeRequired)
            {
                lstLog.Invoke(new Action(() =>
                {
                    lstLog.Items.Add(message);
                    lstLog.SelectedIndex = lstLog.Items.Count - 1;
                    lstLog.SelectedIndex = -1;
                }));
            }
            else
            {
                lstLog.Items.Add(message);
                lstLog.SelectedIndex = lstLog.Items.Count - 1;
                lstLog.SelectedIndex = -1;
            }
        }

        private void UpdateStatistics()
        {
            int total = antivirus.GetTotalViruses();
            int detected = antivirus.GetDetectedViruses();
            int protectedCount = antivirus.GetProtectedViruses();

            lblVirusCount.Text = $"Virüs Sayısı: {total}";
            lblDetectedCount.Text = $"Tespit Edilen: {detected}/{total}";
            lblProtectedCount.Text = $"Korunanlar: {protectedCount}/{total}";
        }

        private void btnCreateVirus_Click(object sender, EventArgs e)
        {
            string virusName = txtVirusName.Text.Trim();
            string virusType = txtVirusType.Text.Trim();

            if (string.IsNullOrWhiteSpace(virusName) || string.IsNullOrWhiteSpace(virusType))
            {
                MessageBox.Show("Virüs adı ve türü boş olamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Virus newVirus = new Virus(virusName, virusType, AddLog);
            allViruses.Add(newVirus);
            antivirus.AddVirus(newVirus);

            newVirus.Infect();

            if (random.Next(2) == 0)
            {
                newVirus.Hide();
            }

            if (random.Next(10) < 3)
            {
                newVirus.Strengthen();
            }

            UpdateStatistics();

            AddLog($"\n✓ Yeni virüs oluşturuldu: {newVirus}");
            lblStatus.Text = $"Durum: {virusName} virüsü oluşturuldu";

            string[] names = { "Trojan", "Worm", "Ransomware", "Spyware", "Adware", "Rootkit" };
            string[] types = { "Dosya", "Ağ", "Boot", "Makro", "Script", "Polymorphic" };

            txtVirusName.Text = $"{names[random.Next(names.Length)]}-{allViruses.Count + 1:000}";
            txtVirusType.Text = $"{types[random.Next(types.Length)]} {virusType.Split(' ')[0]}";
        }

        private void btnRunAntivirus_Click(object sender, EventArgs e)
        {
            if (allViruses.Count == 0)
            {
                MessageBox.Show("Önce virüs oluşturmalısınız!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddLog("\n════════════════════════════════════════════════");
            AddLog("Antivirüs taraması başlatılıyor...");
            lblStatus.Text = "Durum: Tarama başlatılıyor...";

            scanProgress = 0;
            prgAntivirus.Value = 0;
            timerAntivirus.Start();
        }

        private void btnProtectVirus_Click(object sender, EventArgs e)
        {
            if (allViruses.Count == 0)
            {
                MessageBox.Show("Korunacak virüs bulunamadı!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Virus lastVirus = allViruses[allViruses.Count - 1];

            if (lastVirus.IsProtected)
            {
                AddLog($"\nℹ️  {lastVirus.Name} zaten korunuyor!");
                return;
            }

            lastVirus.IsProtected = true;
            lastVirus.Strengthen();
            lastVirus.Hide();

            UpdateStatistics();

            AddLog($"\n🛡️  {lastVirus.Name} virüsü KORUMAYA ALINDI!");
            AddLog($"   • Güç: {lastVirus.Strength}");
            AddLog($"   • Gizlilik: {lastVirus.StealthLevel}");
            AddLog($"   • Antivirüs tespitinden kaçma şansı arttı!");

            lblStatus.Text = $"Durum: {lastVirus.Name} korumaya alındı";
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            if (allViruses.Count == 0)
            {
                MessageBox.Show("Henüz virüs oluşturulmadı!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string info = "╔══════════════════════════════════════════════╗\n";
            info += "║           VİRÜS BİLGİLERİ                   ║\n";
            info += "╚══════════════════════════════════════════════╝\n\n";

            int protectedCount = 0;
            int detectedCount = 0;
            int totalStrength = 0;
            int totalStealth = 0;

            for (int i = 0; i < allViruses.Count; i++)
            {
                var virus = allViruses[i];
                info += $"[{i + 1:00}] {virus}\n";

                if (virus.IsProtected) protectedCount++;
                if (virus.IsDetected) detectedCount++;
                totalStrength += virus.Strength;
                totalStealth += virus.StealthLevel;
            }

            double avgStrength = allViruses.Count > 0 ? (double)totalStrength / allViruses.Count : 0;
            double avgStealth = allViruses.Count > 0 ? (double)totalStealth / allViruses.Count : 0;

            info += "\n╔══════════════════════════════════════════════╗\n";
            info += "║           İSTATİSTİKLER                    ║\n";
            info += "╠══════════════════════════════════════════════╣\n";
            info += $"║ Toplam Virüs: {allViruses.Count,27} ║\n";
            info += $"║ Korunan Virüs: {protectedCount,26} ║\n";
            info += $"║ Tespit Edilen: {detectedCount,26} ║\n";
            info += $"║ Ortalama Güç: {avgStrength:F1}%{24} ║\n";
            info += $"║ Ortalama Gizlilik: {avgStealth:F1}%{20} ║\n";
            info += $"║ Antivirüs Gücü: {antivirus.ScanPower}%{24} ║\n";
            info += "╚══════════════════════════════════════════════╝";

            MessageBox.Show(info, "Detaylı Virüs Raporu",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
            AddLog("╔══════════════════════════════════════════════╗");
            AddLog("║    LOG TEMİZLENDİ                          ║");
            AddLog("║    " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "                ║");
            AddLog("╚══════════════════════════════════════════════╝");
            lblStatus.Text = "Durum: Log temizlendi";
        }

        private void btnSimulateAttack_Click(object sender, EventArgs e)
        {
            AddLog("\n════════════════════════════════════════════════");
            AddLog("SALDIRI SİMÜLASYONU BAŞLATILIYOR...");
            AddLog("Çoklu virüs oluşturuluyor...");

            int attackCount = random.Next(3, 8);
            string[] attackNames = { "DarkTrojan", "NetWorm", "CryptoLocker", "SpyBot", "KeyLogger", "Zombie" };
            string[] attackTypes = { "Advanced", "Stealth", "Polymorphic", "Encrypted", "Persistent" };

            for (int i = 0; i < attackCount; i++)
            {
                string name = $"{attackNames[random.Next(attackNames.Length)]}-{allViruses.Count + 1:000}";
                string type = $"{attackTypes[random.Next(attackTypes.Length)]} Threat";

                Virus virus = new Virus(name, type, AddLog);
                allViruses.Add(virus);
                antivirus.AddVirus(virus);

                virus.Infect();

                if (random.Next(2) == 0) virus.Hide();
                if (random.Next(2) == 0) virus.Strengthen();

                if (i == 0 && allViruses.Count > 0)
                {
                    virus.IsProtected = true;
                }

                AddLog($"   • {virus.Name} oluşturuldu");

                System.Threading.Thread.Sleep(100);
            }

            UpdateStatistics();

            AddLog($"\n✓ {attackCount} yeni virüs saldırısı simüle edildi!");
            AddLog($"⚠️  Toplam virüs sayısı: {allViruses.Count}");

            lblStatus.Text = $"Durum: {attackCount} virüslü saldırı simüle edildi";

            antivirus.ImproveScan();
        }

        private void timerAntivirus_Tick(object sender, EventArgs e)
        {
            scanProgress += 5;

            if (scanProgress <= 100)
            {
                prgAntivirus.Value = scanProgress;
                lblStatus.Text = $"Durum: Tarama yapılıyor... %{scanProgress}";

                if (scanProgress == 100)
                {
                    timerAntivirus.Stop();

                    antivirus.Scan();

                    UpdateStatistics();

                    int detected = antivirus.GetDetectedViruses();
                    int total = antivirus.GetTotalViruses();

                    lblStatus.Text = $"Durum: Tarama tamamlandı! {detected}/{total} virüs tespit edildi.";
                    prgAntivirus.Value = 0;

                    MessageBox.Show(
                        $"╔══════════════════════════════════════════════╗\n" +
                        $"║            TARAMA SONUCU                    ║\n" +
                        $"╠══════════════════════════════════════════════╣\n" +
                        $"║ Toplam Taranan: {total,26} ║\n" +
                        $"║ Tespit Edilen: {detected,27} ║\n" +
                        $"║ Tespit Oranı: %{(total > 0 ? (detected * 100 / total) : 0),25} ║\n" +
                        $"║ Korunan Virüs: {antivirus.GetProtectedViruses(),26} ║\n" +
                        $"║ Antivirüs Gücü: %{antivirus.ScanPower,24} ║\n" +
                        $"╚══════════════════════════════════════════════╝",
                        "Tarama Raporu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // PictureBox'lara yazı ekleyelim
            using (Graphics g = pictureBox1.CreateGraphics())
            {
                g.Clear(Color.Red);
                using (Font font = new Font("Arial", 10, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    g.DrawString("VIRUS", font, brush, 25, 40);
                }
            }

            using (Graphics g = pictureBox2.CreateGraphics())
            {
                g.Clear(Color.Green);
                using (Font font = new Font("Arial", 10, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    g.DrawString("ANTIVIRUS", font, brush, 10, 40);
                }
            }

            AddLog("\n════════════════════════════════════════════════");
            AddLog("Başlangıç virüsleri oluşturuluyor...");

            Virus virus1 = new Virus("Trojan-Starter", "Basic Trojan", AddLog);
            Virus virus2 = new Virus("Worm-Example", "Network Worm", AddLog);

            allViruses.Add(virus1);
            allViruses.Add(virus2);
            antivirus.AddVirus(virus1);
            antivirus.AddVirus(virus2);

            virus1.Infect();
            virus2.Infect();

            virus1.IsProtected = true;
            virus1.Strengthen();

            UpdateStatistics();

            AddLog($"✓ 2 başlangıç virüsü oluşturuldu");
            AddLog($"• {virus1.Name} (Korunan)");
            AddLog($"• {virus2.Name}");
            AddLog("════════════════════════════════════════════════");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (allViruses.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Simülasyonu kapatmak istediğinize emin misiniz?\n\n" +
                    $"Toplam virüs sayısı: {allViruses.Count}\n" +
                    $"Tespit edilen: {antivirus.GetDetectedViruses()}",
                    "Çıkış Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    AddLog("\n════════════════════════════════════════════════");
                    AddLog("Simülasyon sonlandırılıyor...");
                    AddLog("Tüm veriler siliniyor...");
                    AddLog("ÇIKIŞ YAPILDI - " + DateTime.Now.ToString("HH:mm:ss"));
                }
            }
        }
    }
}