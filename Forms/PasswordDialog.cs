using System;
using System.Windows.Forms;

namespace StoreAccountant.Forms
{
    public partial class PasswordDialog : Form
    {
        private TextBox txtPassword;
        private Button btnOK;
        private Button btnCancel;
        private Label lblMessage;
        
        public bool IsPasswordCorrect { get; private set; }
        private const string ADMIN_PASSWORD = "it@admin1234!";
        
        public PasswordDialog(string operation)
        {
            InitializeComponent();
            lblMessage.Text = $"أدخل كلمة المرور لتأكيد عملية {operation}";
        }
        
        private void InitializeComponent()
        {
            this.Text = "تأكيد كلمة المرور";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.White;
            
            lblMessage = new Label
            {
                Text = "أدخل كلمة المرور للمتابعة:",
                Location = new Point(20, 20),
                Size = new Size(340, 30),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                TextAlign = ContentAlignment.MiddleRight
            };
            
            var lblPassword = new Label
            {
                Text = "كلمة المرور:",
                Location = new Point(280, 60),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleRight
            };
            
            txtPassword = new TextBox
            {
                Location = new Point(80, 60),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true
            };
            
            btnOK = new Button
            {
                Text = "✓ موافق",
                Location = new Point(200, 110),
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            btnCancel = new Button
            {
                Text = "✗ إلغاء",
                Location = new Point(100, 110),
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            this.Controls.AddRange(new Control[] { lblMessage, lblPassword, txtPassword, btnOK, btnCancel });
            
            btnOK.Click += BtnOK_Click;
            btnCancel.Click += (s, e) => { IsPasswordCorrect = false; DialogResult = DialogResult.Cancel; };
            txtPassword.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) BtnOK_Click(s, e); };
            
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
        
        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == ADMIN_PASSWORD)
            {
                IsPasswordCorrect = true;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("كلمة المرور غير صحيحة! يرجى المحاولة مرة أخرى", "خطأ في المصادقة",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
        
        public static bool ShowPasswordDialog(string operation, IWin32Window owner = null)
        {
            using var dialog = new PasswordDialog(operation);
            var result = dialog.ShowDialog(owner);
            return result == DialogResult.OK && dialog.IsPasswordCorrect;
        }
    }
}