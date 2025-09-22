using StoreAccountant.Services;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class DashboardForm : BaseForm
    {
        private System.Windows.Forms.Timer _refreshTimer;

        public DashboardForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
            
            // Setup refresh timer
            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 30000; // Refresh every 30 seconds
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private async void RefreshTimer_Tick(object sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private async Task LoadDashboardDataAsync()
        {
            try
            {
                var dashboardData = await _dataService.GetDashboardStatsAsync();
                
                // Update dashboard statistics - Use Iraqi Dinar formatting
                lblTodaySales.Text = $"{dashboardData["TodaySales"]:N0} د.ع";
                lblMonthSales.Text = $"{dashboardData["MonthSales"]:N0} د.ع";
                lblTotalProducts.Text = dashboardData["TotalProducts"].ToString();
                lblLowStockCount.Text = dashboardData["LowStockCount"].ToString();
                lblTotalCustomers.Text = dashboardData["TotalCustomers"].ToString();
                
                // Load recent sales
                await LoadRecentSalesAsync();
                
                // Load low stock products
                await LoadLowStockProductsAsync();
                
                // Update last refresh time
                lblLastRefresh.Text = $"آخر تحديث: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات لوحة التحكم: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private async Task LoadRecentSalesAsync()
        {
            try
            {
                var recentSales = await _dataService.GetRecentSalesAsync(7); // Last 7 days
                
                dgvRecentSales.DataSource = recentSales.Select(s => new
                {
                    InvoiceNumber = s.InvoiceNumber,
                    CustomerName = s.Customer?.Name ?? "عميل نقدي",
                    TotalAmount = s.TotalAmount,
                    SaleDate = s.SaleDate,
                    Status = GetStatusText(s.Status)
                }).ToList();
                
                // Configure columns
                if (dgvRecentSales.Columns.Count > 0)
                {
                    dgvRecentSales.Columns["InvoiceNumber"].HeaderText = "رقم الفاتورة";
                    dgvRecentSales.Columns["CustomerName"].HeaderText = "العميل";
                    dgvRecentSales.Columns["TotalAmount"].HeaderText = "المبلغ الإجمالي (د.ع)";
                    dgvRecentSales.Columns["SaleDate"].HeaderText = "تاريخ البيع";
                    dgvRecentSales.Columns["Status"].HeaderText = "الحالة";
                    
                    dgvRecentSales.Columns["TotalAmount"].DefaultCellStyle.Format = "N0";
                    dgvRecentSales.Columns["SaleDate"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm";
                }
            }
            catch (Exception ex)
            {
                // Handle error silently for dashboard
                lblLastRefresh.Text = $"خطأ في تحميل المبيعات الأخيرة: {ex.Message}";
            }
        }

        private async Task LoadLowStockProductsAsync()
        {
            try
            {
                var lowStockProducts = await _dataService.GetLowStockProductsAsync();
                
                dgvLowStock.DataSource = lowStockProducts.Select(p => new
                {
                    ProductName = p.Name,
                    ProductNameArabic = p.NameArabic,
                    CurrentStock = p.StockQuantity,
                    MinLevel = p.MinStockLevel,
                    Category = p.Category?.Name ?? "غير محدد"
                }).ToList();
                
                // Configure columns
                if (dgvLowStock.Columns.Count > 0)
                {
                    dgvLowStock.Columns["ProductName"].HeaderText = "اسم المنتج";
                    dgvLowStock.Columns["ProductNameArabic"].HeaderText = "الاسم بالعربية";
                    dgvLowStock.Columns["CurrentStock"].HeaderText = "المخزون الحالي";
                    dgvLowStock.Columns["MinLevel"].HeaderText = "الحد الأدنى";
                    dgvLowStock.Columns["Category"].HeaderText = "الفئة";
                }
            }
            catch (Exception ex)
            {
                // Handle error silently for dashboard
                lblLastRefresh.Text = $"خطأ في تحميل المنتجات منخفضة المخزون: {ex.Message}";
            }
        }

        private string GetStatusText(Models.SaleStatus status)
        {
            return status switch
            {
                Models.SaleStatus.Pending => "في الانتظار",
                Models.SaleStatus.Completed => "مكتملة",
                Models.SaleStatus.Cancelled => "ملغية",
                Models.SaleStatus.Returned => "مرتجعة",
                _ => "غير معروف"
            };
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _ = LoadDashboardDataAsync();
        }

        private void btnQuickSale_Click(object sender, EventArgs e)
        {
            // Open quick sale form
            var quickSaleForm = new QuickSaleForm(_dataService);
            if (quickSaleForm.ShowDialog() == DialogResult.OK)
            {
                // Refresh dashboard after sale
                _ = LoadDashboardDataAsync();
            }
        }

        private void btnViewAllSales_Click(object sender, EventArgs e)
        {
            // This would typically navigate to sales form
            // For now, just show a message
            MessageBox.Show("سيتم فتح شاشة المبيعات", "معلومات",
                MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
        }

        private void btnManageInventory_Click(object sender, EventArgs e)
        {
            // This would typically navigate to inventory form
            MessageBox.Show("سيتم فتح شاشة إدارة المخزون", "معلومات",
                MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}