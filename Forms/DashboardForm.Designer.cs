namespace StoreAccountant.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Main dashboard layout with proper Arabic RTL support
            CreateDashboardLayout();
            
            this.Text = "لوحة التحكم الرئيسية";
            this.Size = new Size(1200, 800);
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Load += this.DashboardForm_Load;
            this.ResumeLayout(false);
        }

        private void CreateDashboardLayout()
        {
            // Initialize all controls
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.panelStats = new Panel();
            this.cardTodaySales = new Panel();
            this.lblTodaySales = new Label();
            this.lblTodaySalesTitle = new Label();
            this.cardMonthSales = new Panel();
            this.lblMonthSales = new Label();
            this.lblMonthSalesTitle = new Label();
            this.cardTotalProducts = new Panel();
            this.lblTotalProducts = new Label();
            this.lblTotalProductsTitle = new Label();
            this.cardLowStock = new Panel();
            this.lblLowStockCount = new Label();
            this.lblLowStockTitle = new Label();
            this.cardTotalCustomers = new Panel();
            this.lblTotalCustomers = new Label();
            this.lblTotalCustomersTitle = new Label();
            this.panelActions = new Panel();
            this.btnRefresh = new Button();
            this.btnQuickSale = new Button();
            this.btnViewAllSales = new Button();
            this.btnManageInventory = new Button();
            this.panelRecentSales = new Panel();
            this.dgvRecentSales = new DataGridView();
            this.lblRecentSalesTitle = new Label();
            this.panelLowStockProducts = new Panel();
            this.dgvLowStock = new DataGridView();
            this.lblLowStockProductsTitle = new Label();
            this.panelFooter = new Panel();
            this.lblLastRefresh = new Label();
            
            // Main layout - RTL configuration
            this.tableLayoutPanel1.Dock = DockStyle.Fill;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Padding = new Padding(20);
            
            // Configure statistics panel
            ConfigureStatsPanel();
            
            // Configure action buttons panel
            ConfigureActionsPanel();
            
            // Configure recent sales panel
            ConfigureRecentSalesPanel();
            
            // Configure low stock panel
            ConfigureLowStockPanel();
            
            // Configure footer
            ConfigureFooterPanel();
            
            // Add panels to main layout
            this.tableLayoutPanel1.Controls.Add(this.panelStats, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelActions, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelRecentSales, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panelLowStockProducts, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.panelFooter, 0, 2);
            this.tableLayoutPanel1.SetColumnSpan(this.panelFooter, 2);
            
            this.Controls.Add(this.tableLayoutPanel1);
        }
        
        private void ConfigureStatsPanel()
        {
            this.panelStats.Dock = DockStyle.Fill;
            this.panelStats.Padding = new Padding(10);
            
            // Create stats cards in a flow layout
            var flowLayoutStats = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = true,
                AutoScroll = true
            };
            
            // Today Sales Card
            CreateStatsCard(cardTodaySales, lblTodaySalesTitle, lblTodaySales, 
                "مبيعات اليوم", "0 د.ع", Color.FromArgb(241, 196, 15));
            
            // Month Sales Card
            CreateStatsCard(cardMonthSales, lblMonthSalesTitle, lblMonthSales, 
                "مبيعات الشهر", "0 د.ع", Color.FromArgb(39, 174, 96));
            
            // Products Card
            CreateStatsCard(cardTotalProducts, lblTotalProductsTitle, lblTotalProducts, 
                "إجمالي المنتجات", "0", Color.FromArgb(52, 152, 219));
            
            // Low Stock Card
            CreateStatsCard(cardLowStock, lblLowStockTitle, lblLowStockCount, 
                "منتجات منخفضة المخزون", "0", Color.FromArgb(231, 76, 60));
            
            // Customers Card
            CreateStatsCard(cardTotalCustomers, lblTotalCustomersTitle, lblTotalCustomers, 
                "إجمالي العملاء", "0", Color.FromArgb(155, 89, 182));
            
            flowLayoutStats.Controls.AddRange(new Control[] {
                cardTodaySales, cardMonthSales, cardTotalProducts, cardLowStock, cardTotalCustomers
            });
            
            this.panelStats.Controls.Add(flowLayoutStats);
        }
        
        private void CreateStatsCard(Panel card, Label titleLabel, Label valueLabel, string title, string value, Color bgColor)
        {
            card.Size = new Size(200, 120);
            card.BackColor = bgColor;
            card.Margin = new Padding(5);
            card.Padding = new Padding(15);
            
            titleLabel.Text = title;
            titleLabel.ForeColor = Color.White;
            titleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            titleLabel.TextAlign = ContentAlignment.TopRight;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 40;
            
            valueLabel.Text = value;
            valueLabel.ForeColor = Color.White;
            valueLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            valueLabel.TextAlign = ContentAlignment.MiddleCenter;
            valueLabel.Dock = DockStyle.Fill;
            
            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
        }
        
        private void ConfigureActionsPanel()
        {
            this.panelActions.Dock = DockStyle.Fill;
            this.panelActions.Padding = new Padding(10);
            this.panelActions.BackColor = Color.White;
            
            var actionsTitle = new Label()
            {
                Text = "الإجراءات السريعة",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.TopRight,
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var actionsFlow = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0)
            };
            
            // Configure action buttons
            CreateActionButton(btnRefresh, "🔄 تحديث البيانات", Color.FromArgb(52, 152, 219));
            CreateActionButton(btnQuickSale, "⚡ بيع سريع", Color.FromArgb(231, 76, 60));
            CreateActionButton(btnViewAllSales, "📊 عرض جميع المبيعات", Color.FromArgb(39, 174, 96));
            CreateActionButton(btnManageInventory, "📦 إدارة المخزون", Color.FromArgb(155, 89, 182));
            
            actionsFlow.Controls.AddRange(new Control[] {
                btnRefresh, btnQuickSale, btnViewAllSales, btnManageInventory
            });
            
            this.panelActions.Controls.Add(actionsFlow);
            this.panelActions.Controls.Add(actionsTitle);
            
            // Wire up events
            btnRefresh.Click += btnRefresh_Click;
            btnQuickSale.Click += btnQuickSale_Click;
            btnViewAllSales.Click += btnViewAllSales_Click;
            btnManageInventory.Click += btnManageInventory_Click;
        }
        
        private void CreateActionButton(Button btn, string text, Color bgColor)
        {
            btn.Text = text;
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Size = new Size(180, 45);
            btn.Margin = new Padding(0, 5, 0, 5);
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleRight;
            btn.Padding = new Padding(15, 0, 15, 0);
            btn.Cursor = Cursors.Hand;
        }
        
        private void ConfigureRecentSalesPanel()
        {
            this.panelRecentSales.Dock = DockStyle.Fill;
            this.panelRecentSales.Padding = new Padding(10);
            this.panelRecentSales.BackColor = Color.White;
            
            this.lblRecentSalesTitle.Text = "المبيعات الأخيرة (آخر 7 أيام)";
            this.lblRecentSalesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblRecentSalesTitle.TextAlign = ContentAlignment.TopRight;
            this.lblRecentSalesTitle.Dock = DockStyle.Top;
            this.lblRecentSalesTitle.Height = 40;
            this.lblRecentSalesTitle.ForeColor = Color.FromArgb(52, 73, 94);
            
            this.dgvRecentSales.Dock = DockStyle.Fill;
            this.dgvRecentSales.BackgroundColor = Color.White;
            this.dgvRecentSales.RightToLeft = RightToLeft.Yes;
            this.dgvRecentSales.ReadOnly = true;
            this.dgvRecentSales.AllowUserToAddRows = false;
            this.dgvRecentSales.AllowUserToDeleteRows = false;
            this.dgvRecentSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentSales.BorderStyle = BorderStyle.None;
            this.dgvRecentSales.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            this.dgvRecentSales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvRecentSales.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            
            this.panelRecentSales.Controls.Add(this.dgvRecentSales);
            this.panelRecentSales.Controls.Add(this.lblRecentSalesTitle);
        }
        
        private void ConfigureLowStockPanel()
        {
            this.panelLowStockProducts.Dock = DockStyle.Fill;
            this.panelLowStockProducts.Padding = new Padding(10);
            this.panelLowStockProducts.BackColor = Color.White;
            
            this.lblLowStockProductsTitle.Text = "تنبيهات المخزون المنخفض";
            this.lblLowStockProductsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblLowStockProductsTitle.TextAlign = ContentAlignment.TopRight;
            this.lblLowStockProductsTitle.Dock = DockStyle.Top;
            this.lblLowStockProductsTitle.Height = 40;
            this.lblLowStockProductsTitle.ForeColor = Color.FromArgb(52, 73, 94);
            
            this.dgvLowStock.Dock = DockStyle.Fill;
            this.dgvLowStock.BackgroundColor = Color.White;
            this.dgvLowStock.RightToLeft = RightToLeft.Yes;
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.AllowUserToDeleteRows = false;
            this.dgvLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStock.BorderStyle = BorderStyle.None;
            this.dgvLowStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            this.dgvLowStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvLowStock.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            
            this.panelLowStockProducts.Controls.Add(this.dgvLowStock);
            this.panelLowStockProducts.Controls.Add(this.lblLowStockProductsTitle);
        }
        
        private void ConfigureFooterPanel()
        {
            this.panelFooter.Dock = DockStyle.Fill;
            this.panelFooter.BackColor = Color.FromArgb(52, 73, 94);
            this.panelFooter.Padding = new Padding(20, 0, 20, 0);
            
            this.lblLastRefresh.Text = "آخر تحديث: --:--:--";
            this.lblLastRefresh.ForeColor = Color.White;
            this.lblLastRefresh.Font = new Font("Segoe UI", 10F);
            this.lblLastRefresh.TextAlign = ContentAlignment.MiddleRight;
            this.lblLastRefresh.Dock = DockStyle.Fill;
            
            this.panelFooter.Controls.Add(this.lblLastRefresh);
        }
        


        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelStats;
        private Panel cardTodaySales;
        private Label lblTodaySales;
        private Label lblTodaySalesTitle;
        private Panel cardMonthSales;
        private Label lblMonthSales;
        private Label lblMonthSalesTitle;
        private Panel cardTotalProducts;
        private Label lblTotalProducts;
        private Label lblTotalProductsTitle;
        private Panel cardLowStock;
        private Label lblLowStockCount;
        private Label lblLowStockTitle;
        private Panel cardTotalCustomers;
        private Label lblTotalCustomers;
        private Label lblTotalCustomersTitle;
        private Panel panelActions;
        private Button btnRefresh;
        private Button btnQuickSale;
        private Button btnViewAllSales;
        private Button btnManageInventory;
        private Panel panelRecentSales;
        private DataGridView dgvRecentSales;
        private Label lblRecentSalesTitle;
        private Panel panelLowStockProducts;
        private DataGridView dgvLowStock;
        private Label lblLowStockProductsTitle;
        private Panel panelFooter;
        private Label lblLastRefresh;
    }
}