namespace StoreAccountant.Forms
{
    partial class MainForm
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
            this.panelSidebar = new Panel();
            this.btnBackup = new Button();
            this.btnReports = new Button();
            this.btnAnalysis = new Button();
            this.btnSearch = new Button();
            this.btnSoldItems = new Button();
            this.btnInventory = new Button();
            this.btnSales = new Button();
            this.btnProducts = new Button();
            this.btnCustomers = new Button();
            this.btnDashboard = new Button();
            this.btnTestLayout = new Button();
            this.panelLogo = new Panel();
            this.lblTitle = new Label();
            this.panelTopbar = new Panel();
            this.lblUserName = new Label();
            this.lblDateTime = new Label();
            this.btnMinimize = new Button();
            this.btnMaximize = new Button();
            this.btnClose = new Button();
            this.panelMain = new Panel();
            this.panelSidebar.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTopbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = Color.FromArgb(51, 51, 76);
            this.panelSidebar.Controls.Add(this.btnBackup);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnAnalysis);
            this.panelSidebar.Controls.Add(this.btnSearch);
            this.panelSidebar.Controls.Add(this.btnSoldItems);
            this.panelSidebar.Controls.Add(this.btnInventory);
            this.panelSidebar.Controls.Add(this.btnSales);
            this.panelSidebar.Controls.Add(this.btnProducts);
            this.panelSidebar.Controls.Add(this.btnCustomers);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.btnTestLayout);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = DockStyle.Right;
            this.panelSidebar.Location = new Point(980, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new Size(220, 700);
            this.panelSidebar.TabIndex = 0;
            this.panelSidebar.RightToLeft = RightToLeft.Yes;
            // 
            // btnBackup
            // 
            this.btnBackup.BackColor = Color.FromArgb(51, 51, 76);
            this.btnBackup.Dock = DockStyle.Top;
            this.btnBackup.FlatAppearance.BorderSize = 0;
            this.btnBackup.FlatStyle = FlatStyle.Flat;
            this.btnBackup.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnBackup.ForeColor = Color.White;
            this.btnBackup.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnBackup.Location = new Point(0, 500);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Padding = new Padding(12, 0, 0, 0);
            this.btnBackup.RightToLeft = RightToLeft.Yes;
            this.btnBackup.Size = new Size(220, 60);
            this.btnBackup.TabIndex = 7;
            this.btnBackup.Text = "🔄 النسخ الاحتياطي";
            this.btnBackup.TextAlign = ContentAlignment.MiddleRight;
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += this.btnBackup_Click;
            // 
            // btnReports
            // 
            this.btnReports.BackColor = Color.FromArgb(51, 51, 76);
            this.btnReports.Dock = DockStyle.Top;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = FlatStyle.Flat;
            this.btnReports.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnReports.ForeColor = Color.White;
            this.btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnReports.Location = new Point(0, 440);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new Padding(12, 0, 0, 0);
            this.btnReports.RightToLeft = RightToLeft.Yes;
            this.btnReports.Size = new Size(220, 60);
            this.btnReports.TabIndex = 6;
            this.btnReports.Text = "📊 التقارير";
            this.btnReports.TextAlign = ContentAlignment.MiddleRight;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += this.btnReports_Click;
            // 
            // btnAnalysis
            // 
            this.btnAnalysis.BackColor = Color.FromArgb(51, 51, 76);
            this.btnAnalysis.Dock = DockStyle.Top;
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.FlatStyle = FlatStyle.Flat;
            this.btnAnalysis.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnAnalysis.ForeColor = Color.White;
            this.btnAnalysis.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnAnalysis.Location = new Point(0, 440);
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.Padding = new Padding(12, 0, 0, 0);
            this.btnAnalysis.RightToLeft = RightToLeft.Yes;
            this.btnAnalysis.Size = new Size(220, 60);
            this.btnAnalysis.TabIndex = 10;
            this.btnAnalysis.Text = "📈 تحليل البيانات";
            this.btnAnalysis.TextAlign = ContentAlignment.MiddleRight;
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += this.btnAnalysis_Click;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = Color.FromArgb(51, 51, 76);
            this.btnSearch.Dock = DockStyle.Top;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnSearch.Location = new Point(0, 380);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Padding = new Padding(12, 0, 0, 0);
            this.btnSearch.RightToLeft = RightToLeft.Yes;
            this.btnSearch.Size = new Size(220, 60);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "🔍 البحث المتقدم";
            this.btnSearch.TextAlign = ContentAlignment.MiddleRight;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += this.btnSearch_Click;
            // 
            // btnSoldItems
            // 
            this.btnSoldItems.BackColor = Color.FromArgb(51, 51, 76);
            this.btnSoldItems.Dock = DockStyle.Top;
            this.btnSoldItems.FlatAppearance.BorderSize = 0;
            this.btnSoldItems.FlatStyle = FlatStyle.Flat;
            this.btnSoldItems.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnSoldItems.ForeColor = Color.White;
            this.btnSoldItems.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnSoldItems.Location = new Point(0, 300);
            this.btnSoldItems.Name = "btnSoldItems";
            this.btnSoldItems.Padding = new Padding(12, 0, 0, 0);
            this.btnSoldItems.RightToLeft = RightToLeft.Yes;
            this.btnSoldItems.Size = new Size(220, 60);
            this.btnSoldItems.TabIndex = 9;
            this.btnSoldItems.Text = "📈 الأصناف المباعة";
            this.btnSoldItems.TextAlign = ContentAlignment.MiddleRight;
            this.btnSoldItems.UseVisualStyleBackColor = false;
            this.btnSoldItems.Click += this.btnSoldItems_Click;
            // 
            // btnInventory
            // 
            this.btnInventory.BackColor = Color.FromArgb(51, 51, 76);
            this.btnInventory.Dock = DockStyle.Top;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = FlatStyle.Flat;
            this.btnInventory.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnInventory.ForeColor = Color.White;
            this.btnInventory.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnInventory.Location = new Point(0, 340);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Padding = new Padding(12, 0, 0, 0);
            this.btnInventory.RightToLeft = RightToLeft.Yes;
            this.btnInventory.Size = new Size(220, 60);
            this.btnInventory.TabIndex = 5;
            this.btnInventory.Text = "📦 المخزون";
            this.btnInventory.TextAlign = ContentAlignment.MiddleRight;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += this.btnInventory_Click;
            // 
            // btnSales
            // 
            this.btnSales.BackColor = Color.FromArgb(51, 51, 76);
            this.btnSales.Dock = DockStyle.Top;
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatStyle = FlatStyle.Flat;
            this.btnSales.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnSales.ForeColor = Color.White;
            this.btnSales.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnSales.Location = new Point(0, 280);
            this.btnSales.Name = "btnSales";
            this.btnSales.Padding = new Padding(12, 0, 0, 0);
            this.btnSales.RightToLeft = RightToLeft.Yes;
            this.btnSales.Size = new Size(220, 60);
            this.btnSales.TabIndex = 4;
            this.btnSales.Text = "💰 المبيعات";
            this.btnSales.TextAlign = ContentAlignment.MiddleRight;
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += this.btnSales_Click;
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = Color.FromArgb(51, 51, 76);
            this.btnProducts.Dock = DockStyle.Top;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = FlatStyle.Flat;
            this.btnProducts.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnProducts.ForeColor = Color.White;
            this.btnProducts.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnProducts.Location = new Point(0, 220);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Padding = new Padding(12, 0, 0, 0);
            this.btnProducts.RightToLeft = RightToLeft.Yes;
            this.btnProducts.Size = new Size(220, 60);
            this.btnProducts.TabIndex = 3;
            this.btnProducts.Text = "📦 المنتجات";
            this.btnProducts.TextAlign = ContentAlignment.MiddleRight;
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += this.btnProducts_Click;
            // 
            // btnCustomers
            // 
            this.btnCustomers.BackColor = Color.FromArgb(51, 51, 76);
            this.btnCustomers.Dock = DockStyle.Top;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatStyle = FlatStyle.Flat;
            this.btnCustomers.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnCustomers.ForeColor = Color.White;
            this.btnCustomers.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnCustomers.Location = new Point(0, 160);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Padding = new Padding(12, 0, 0, 0);
            this.btnCustomers.RightToLeft = RightToLeft.Yes;
            this.btnCustomers.Size = new Size(220, 60);
            this.btnCustomers.TabIndex = 2;
            this.btnCustomers.Text = "👥 العملاء";
            this.btnCustomers.TextAlign = ContentAlignment.MiddleRight;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += this.btnCustomers_Click;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = Color.FromArgb(51, 51, 76);
            this.btnDashboard.Dock = DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = FlatStyle.Flat;
            this.btnDashboard.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnDashboard.ForeColor = Color.White;
            this.btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new Point(0, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new Padding(12, 0, 0, 0);
            this.btnDashboard.RightToLeft = RightToLeft.Yes;
            this.btnDashboard.Size = new Size(220, 60);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "🏠 لوحة التحكم";
            this.btnDashboard.TextAlign = ContentAlignment.MiddleRight;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += this.btnDashboard_Click;
            // 
            // btnTestLayout
            // 
            this.btnTestLayout.BackColor = Color.FromArgb(51, 51, 76);
            this.btnTestLayout.Dock = DockStyle.Top;
            this.btnTestLayout.FlatAppearance.BorderSize = 0;
            this.btnTestLayout.FlatStyle = FlatStyle.Flat;
            this.btnTestLayout.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnTestLayout.ForeColor = Color.White;
            this.btnTestLayout.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnTestLayout.Location = new Point(0, 100);
            this.btnTestLayout.Name = "btnTestLayout";
            this.btnTestLayout.Padding = new Padding(12, 0, 0, 0);
            this.btnTestLayout.RightToLeft = RightToLeft.Yes;
            this.btnTestLayout.Size = new Size(220, 60);
            this.btnTestLayout.TabIndex = 1;
            this.btnTestLayout.Text = "🧪 اختبار التخطيط";
            this.btnTestLayout.TextAlign = ContentAlignment.MiddleRight;
            this.btnTestLayout.UseVisualStyleBackColor = false;
            this.btnTestLayout.Click += this.btnTestLayout_Click;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            this.panelLogo.Controls.Add(this.lblTitle);
            this.panelLogo.Dock = DockStyle.Top;
            this.panelLogo.Location = new Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new Size(220, 80);
            this.panelLogo.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(25, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(170, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام المبيعات";
            // 
            // panelTopbar
            // 
            this.panelTopbar.BackColor = Color.FromArgb(39, 39, 58);
            this.panelTopbar.Controls.Add(this.lblUserName);
            this.panelTopbar.Controls.Add(this.lblDateTime);
            this.panelTopbar.Controls.Add(this.btnMinimize);
            this.panelTopbar.Controls.Add(this.btnMaximize);
            this.panelTopbar.Controls.Add(this.btnClose);
            this.panelTopbar.Dock = DockStyle.Top;
            this.panelTopbar.Location = new Point(0, 0);
            this.panelTopbar.Name = "panelTopbar";
            this.panelTopbar.Size = new Size(980, 40);
            this.panelTopbar.TabIndex = 1;
            this.panelTopbar.MouseDown += this.panelTopbar_MouseDown;
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = AnchorStyles.Right;
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblUserName.ForeColor = Color.White;
            this.lblUserName.Location = new Point(700, 10);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new Size(120, 19);
            this.lblUserName.TabIndex = 4;
            this.lblUserName.Text = "المستخدم: مسؤول";
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = AnchorStyles.Right;
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblDateTime.ForeColor = Color.White;
            this.lblDateTime.Location = new Point(400, 10);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new Size(150, 19);
            this.lblDateTime.TabIndex = 3;
            this.lblDateTime.Text = "01/01/2024 - 12:00:00";
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnMinimize.BackColor = Color.FromArgb(39, 39, 58);
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = FlatStyle.Flat;
            this.btnMinimize.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnMinimize.ForeColor = Color.White;
            this.btnMinimize.Location = new Point(830, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new Size(50, 40);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.Text = "−";
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += this.btnMinimize_Click;
            // 
            // btnMaximize
            // 
            this.btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnMaximize.BackColor = Color.FromArgb(39, 39, 58);
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatStyle = FlatStyle.Flat;
            this.btnMaximize.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnMaximize.ForeColor = Color.White;
            this.btnMaximize.Location = new Point(880, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new Size(50, 40);
            this.btnMaximize.TabIndex = 1;
            this.btnMaximize.Text = "□";
            this.btnMaximize.UseVisualStyleBackColor = false;
            this.btnMaximize.Click += this.btnMaximize_Click;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnClose.BackColor = Color.FromArgb(39, 39, 58);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(930, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(50, 40);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += this.btnClose_Click;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = Color.FromArgb(240, 242, 247);
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Location = new Point(0, 40);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new Padding(20);
            this.panelMain.Size = new Size(980, 660);
            this.panelMain.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTopbar);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "MainForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Store Accountant";
            this.Load += this.MainForm_Load;
            this.panelSidebar.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            this.panelTopbar.ResumeLayout(false);
            this.panelTopbar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Panel panelLogo;
        private Label lblTitle;
        private Button btnDashboard;
        private Button btnCustomers;
        private Button btnProducts;
        private Button btnSales;
        private Button btnSoldItems;
        private Button btnSearch;
        private Button btnInventory;
        private Button btnAnalysis;
        private Button btnReports;
        private Button btnBackup;
        private Button btnTestLayout;
        private Panel panelTopbar;
        private Button btnClose;
        private Button btnMaximize;
        private Button btnMinimize;
        private Label lblDateTime;
        private Label lblUserName;
        private Panel panelMain;
    }
}