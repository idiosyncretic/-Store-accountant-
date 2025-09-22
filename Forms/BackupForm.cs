using StoreAccountant.Services;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class BackupForm : BaseForm
    {
        public BackupForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "النسخ الاحتياطي واستعادة البيانات";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Padding = new Padding(20);
            
            var lblTitle = new Label
            {
                Text = "النسخ الاحتياطي للبيانات",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };
            
            var panelButtons = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };
            
            var btnBackup = new Button
            {
                Text = "💾 إنشاء نسخة احتياطية",
                Size = new Size(200, 50),
                Location = new Point(200, 50),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            
            var btnRestore = new Button
            {
                Text = "📂 استعادة البيانات",
                Size = new Size(200, 50),
                Location = new Point(200, 120),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            
            var lblInfo = new Label
            {
                Text = "⚠️ تأكد من إغلاق جميع النوافذ الأخرى قبل النسخ الاحتياطي",
                Location = new Point(50, 200),
                Size = new Size(500, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(230, 126, 34)
            };
            
            btnBackup.Click += BtnBackup_Click;
            btnRestore.Click += BtnRestore_Click;
            
            panelButtons.Controls.Add(btnBackup);
            panelButtons.Controls.Add(btnRestore);
            panelButtons.Controls.Add(lblInfo);
            
            this.Controls.Add(panelButtons);
            this.Controls.Add(lblTitle);
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                // Show immediate confirmation
                var confirmResult = MessageBox.Show("هل تريد إنشاء نسخة احتياطية الآن؟\n\nسيتم حفظ النسخة في مجلد منفصل.", 
                    "تأكيد النسخ الاحتياطي", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    
                if (confirmResult != DialogResult.Yes) return;
                
                // Create backup using JsonDataService
                string backupFileName = $"StoreAccountant_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                string desktopBackupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), backupFileName);
                
                if (_dataService.CreateBackup(desktopBackupPath))
                {
                    MessageBox.Show($"تم إنشاء النسخة الاحتياطية بنجاح! ✅\n\nتم حفظ النسخة في:\n{desktopBackupPath}", 
                        "نجح الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    MessageBox.Show("فشل في إنشاء النسخة الاحتياطية.\n\nتأكد من وجود ملف قاعدة البيانات.", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show("تحذير: سيتم استبدال جميع البيانات الحالية. هل تريد المتابعة؟",
                    "تأكيد الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);

                if (result == DialogResult.Yes)
                {
                    var openDialog = new OpenFileDialog
                    {
                        Filter = "JSON Backup files (*.json)|*.json",
                        Title = "اختيار النسخة الاحتياطية"
                    };

                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (_dataService.RestoreBackup(openDialog.FileName))
                        {
                            MessageBox.Show("تم استعادة البيانات بنجاح! سيتم إعادة تشغيل التطبيق.", "نجحت الاستعادة",
                                MessageBoxButtons.OK, MessageBoxIcon.Information,
                                MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            Application.Restart();
                        }
                        else
                        {
                            MessageBox.Show("فشل في استعادة البيانات", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error,
                                MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }


    }
}