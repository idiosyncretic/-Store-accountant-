using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class AnalysisForm : BaseForm
    {
        // UI Controls
        private Panel panelTop;
        private Panel panelMain;
        private TabControl tabControl;
        private TabPage tabSalesAnalysis;
        private TabPage tabProductAnalysis;
        private TabPage tabCustomerAnalysis;
        private TabPage tabFinancialAnalysis;
        
        // Analysis controls
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Button btnAnalyze;

        public AnalysisForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "تحليل بيانات المتجر";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += AnalysisForm_Load;
            
            CreateControls();
            LayoutControls();
        }
        
        private void CreateControls()
        {
            // Top panel for date selection
            panelTop = new Panel 
            { 
                Dock = DockStyle.Top, 
                Height = 80, 
                BackColor = Color.White,
                Padding = new Padding(10)
            };
            
            panelMain = new Panel { Dock = DockStyle.Fill };
            
            // Date controls
            var lblFromDate = new Label
            {
                Text = "من تاريخ:",
                Location = new Point(20, 20),
                Size = new Size(60, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            dtpFromDate = new DateTimePicker
            {
                Location = new Point(90, 20),
                Size = new Size(150, 25),
                Value = DateTime.Today.AddMonths(-1)
            };
            
            var lblToDate = new Label
            {
                Text = "إلى تاريخ:",
                Location = new Point(260, 20),
                Size = new Size(60, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            dtpToDate = new DateTimePicker
            {
                Location = new Point(330, 20),
                Size = new Size(150, 25),
                Value = DateTime.Today
            };
            
            btnAnalyze = new Button
            {
                Text = "📈 تحليل",
                Location = new Point(500, 20),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            // Tab control
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            
            CreateAnalysisTabs();
        }
        
        private void CreateAnalysisTabs()
        {
            // Sales Analysis Tab
            tabSalesAnalysis = new TabPage("تحليل المبيعات");
            CreateSalesAnalysisContent();
            
            // Product Analysis Tab
            tabProductAnalysis = new TabPage("تحليل المنتجات");
            CreateProductAnalysisContent();
            
            // Customer Analysis Tab
            tabCustomerAnalysis = new TabPage("تحليل العملاء");
            CreateCustomerAnalysisContent();
            
            // Financial Analysis Tab
            tabFinancialAnalysis = new TabPage("التحليل المالي");
            CreateFinancialAnalysisContent();
            
            tabControl.TabPages.AddRange(new TabPage[] { 
                tabSalesAnalysis, tabProductAnalysis, tabCustomerAnalysis, tabFinancialAnalysis 
            });
        }
        
        private void CreateSalesAnalysisContent()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            var lblTitle = new Label
            {
                Text = "تحليل أداء المبيعات",
                Location = new Point(10, 10),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            
            var dgv = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(800, 300),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "اليوم", Name = "Date" },
                new DataGridViewTextBoxColumn { HeaderText = "عدد الفواتير", Name = "InvoiceCount" },
                new DataGridViewTextBoxColumn { HeaderText = "إجمالي المبيعات (د.ع)", Name = "TotalSales" },
                new DataGridViewTextBoxColumn { HeaderText = "متوسط قيمة الفاتورة (د.ع)", Name = "AvgInvoice" }
            });
            
            var lblSummary = new Label
            {
                Location = new Point(10, 360),
                Size = new Size(800, 100),
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.LightBlue,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "سيتم عرض ملخص التحليل هنا...",
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            panel.Controls.AddRange(new Control[] { lblTitle, dgv, lblSummary });
            tabSalesAnalysis.Controls.Add(panel);
        }
        
        private void CreateProductAnalysisContent()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            var lblTitle = new Label
            {
                Text = "تحليل أداء المنتجات",
                Location = new Point(10, 10),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            
            var dgv = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(800, 300),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "اسم المنتج", Name = "ProductName" },
                new DataGridViewTextBoxColumn { HeaderText = "عدد القطع المباعة", Name = "QuantitySold" },
                new DataGridViewTextBoxColumn { HeaderText = "إجمالي المبيعات (د.ع)", Name = "TotalRevenue" },
                new DataGridViewTextBoxColumn { HeaderText = "الربح المتوقع (د.ع)", Name = "EstimatedProfit" },
                new DataGridViewTextBoxColumn { HeaderText = "نسبة هامش الربح", Name = "ProfitMargin" }
            });
            
            panel.Controls.AddRange(new Control[] { lblTitle, dgv });
            tabProductAnalysis.Controls.Add(panel);
        }
        
        private void CreateCustomerAnalysisContent()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            var lblTitle = new Label
            {
                Text = "تحليل سلوك العملاء",
                Location = new Point(10, 10),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            
            var dgv = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(800, 300),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "اسم العميل", Name = "CustomerName" },
                new DataGridViewTextBoxColumn { HeaderText = "عدد الفواتير", Name = "InvoiceCount" },
                new DataGridViewTextBoxColumn { HeaderText = "إجمالي المشتريات (د.ع)", Name = "TotalPurchases" },
                new DataGridViewTextBoxColumn { HeaderText = "متوسط قيمة الفاتورة (د.ع)", Name = "AvgInvoice" },
                new DataGridViewTextBoxColumn { HeaderText = "آخر زيارة", Name = "LastVisit" }
            });
            
            panel.Controls.AddRange(new Control[] { lblTitle, dgv });
            tabCustomerAnalysis.Controls.Add(panel);
        }
        
        private void CreateFinancialAnalysisContent()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            var lblTitle = new Label
            {
                Text = "التحليل المالي",
                Location = new Point(10, 10),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            
            // Summary cards
            var panelCards = new Panel
            {
                Location = new Point(10, 50),
                Size = new Size(800, 150),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var lblRevenue = new Label
            {
                Text = "إجمالي الإيرادات: 0 د.ع",
                Location = new Point(20, 20),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var lblProfit = new Label
            {
                Text = "صافي الربح: 0 د.ع",
                Location = new Point(240, 20),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var lblExpenses = new Label
            {
                Text = "إجمالي التكاليف: 0 د.ع",
                Location = new Point(460, 20),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            var lblMargin = new Label
            {
                Text = "هامش الربح: 0%",
                Location = new Point(680, 20),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            panelCards.Controls.AddRange(new Control[] { lblRevenue, lblProfit, lblExpenses, lblMargin });
            
            var dgvTrends = new DataGridView
            {
                Location = new Point(10, 220),
                Size = new Size(800, 200),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            
            dgvTrends.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "الشهر", Name = "Month" },
                new DataGridViewTextBoxColumn { HeaderText = "الإيرادات (د.ع)", Name = "Revenue" },
                new DataGridViewTextBoxColumn { HeaderText = "التكاليف (د.ع)", Name = "Costs" },
                new DataGridViewTextBoxColumn { HeaderText = "صافي الربح (د.ع)", Name = "NetProfit" },
                new DataGridViewTextBoxColumn { HeaderText = "هامش الربح (%)", Name = "ProfitMargin" }
            });
            
            panel.Controls.AddRange(new Control[] { lblTitle, panelCards, dgvTrends });
            tabFinancialAnalysis.Controls.Add(panel);
        }
        
        private void LayoutControls()
        {
            panelTop.Controls.AddRange(new Control[] {
                new Label { Text = "من تاريخ:", Location = new Point(20, 20), Size = new Size(60, 25), Font = new Font("Segoe UI", 10F) },
                dtpFromDate,
                new Label { Text = "إلى تاريخ:", Location = new Point(260, 20), Size = new Size(60, 25), Font = new Font("Segoe UI", 10F) },
                dtpToDate,
                btnAnalyze
            });
            
            panelMain.Controls.Add(tabControl);
            
            this.Controls.Add(panelMain);
            this.Controls.Add(panelTop);
            
            // Event handlers
            btnAnalyze.Click += BtnAnalyze_Click;
        }
        
        private async void AnalysisForm_Load(object sender, EventArgs e)
        {
            await LoadInitialAnalysis();
        }
        
        private async Task LoadInitialAnalysis()
        {
            await PerformAnalysis();
        }
        
        private async void BtnAnalyze_Click(object sender, EventArgs e)
        {
            await PerformAnalysis();
        }
        
        private async Task PerformAnalysis()
        {
            try
            {
                var fromDate = dtpFromDate.Value.Date;
                var toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1); // End of selected day
                
                await LoadSalesAnalysis(fromDate, toDate);
                await LoadProductAnalysis(fromDate, toDate);
                await LoadCustomerAnalysis(fromDate, toDate);
                await LoadFinancialAnalysis(fromDate, toDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحليل البيانات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private async Task LoadSalesAnalysis(DateTime fromDate, DateTime toDate)
        {
            var sales = await _dataService.GetSalesByDateRangeAsync(fromDate, toDate);
            
            var dailySales = sales
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new
                {
                    Date = g.Key.ToString("yyyy/MM/dd"),
                    InvoiceCount = g.Count(),
                    TotalSales = g.Sum(s => s.TotalAmount).ToString("N0"),
                    AvgInvoice = g.Average(s => s.TotalAmount).ToString("N0")
                })
                .OrderBy(x => x.Date)
                .ToList();
            
            var dgv = tabSalesAnalysis.Controls.OfType<Panel>().First().Controls.OfType<DataGridView>().First();
            dgv.DataSource = dailySales;
            
            // Update summary
            var totalSales = sales.Sum(s => s.TotalAmount);
            var totalInvoices = sales.Count;
            var avgInvoice = totalInvoices > 0 ? totalSales / totalInvoices : 0;
            
            var summary = $"ملخص الفترة:\nإجمالي الفواتير: {totalInvoices:N0}\nإجمالي المبيعات: {totalSales:N0} د.ع\nمتوسط قيمة الفاتورة: {avgInvoice:N0} د.ع";
            
            var lblSummary = tabSalesAnalysis.Controls.OfType<Panel>().First().Controls.OfType<Label>().Skip(1).First();
            lblSummary.Text = summary;
        }
        
        private async Task LoadProductAnalysis(DateTime fromDate, DateTime toDate)
        {
            var sales = await _dataService.GetSalesByDateRangeAsync(fromDate, toDate);
            
            var productStats = sales
                .SelectMany(s => s.SaleItems)
                .GroupBy(si => new { si.ProductId, ProductName = si.Product?.Name ?? "غير محدد" })
                .Select(g => new
                {
                    g.Key.ProductName,
                    QuantitySold = g.Sum(si => si.Quantity),
                    TotalRevenue = g.Sum(si => si.TotalAmount).ToString("N0"),
                    EstimatedProfit = g.Sum(si => (si.UnitPrice - (si.Product?.PurchasePrice ?? 0)) * si.Quantity).ToString("N0"),
                    ProfitMargin = g.Average(si => si.Product?.PurchasePrice > 0 ? ((si.UnitPrice - si.Product.PurchasePrice) / si.UnitPrice * 100) : 0).ToString("F1") + "%"
                })
                .OrderByDescending(x => x.QuantitySold)
                .ToList();
            
            var dgv = tabProductAnalysis.Controls.OfType<Panel>().First().Controls.OfType<DataGridView>().First();
            dgv.DataSource = productStats;
        }
        
        private async Task LoadCustomerAnalysis(DateTime fromDate, DateTime toDate)
        {
            var sales = await _dataService.GetSalesByDateRangeAsync(fromDate, toDate);
            
            var customerStats = sales
                .Where(s => s.CustomerId > 1) // Exclude cash customers
                .GroupBy(s => new { s.CustomerId, CustomerName = s.Customer?.Name ?? "عميل مجهول" })
                .Select(g => new
                {
                    g.Key.CustomerName,
                    InvoiceCount = g.Count(),
                    TotalPurchases = g.Sum(s => s.TotalAmount).ToString("N0"),
                    AvgInvoice = g.Average(s => s.TotalAmount).ToString("N0"),
                    LastVisit = g.Max(s => s.SaleDate).ToString("yyyy/MM/dd")
                })
                .OrderByDescending(x => x.InvoiceCount)
                .ToList();
            
            var dgv = tabCustomerAnalysis.Controls.OfType<Panel>().First().Controls.OfType<DataGridView>().First();
            dgv.DataSource = customerStats;
        }
        
        private async Task LoadFinancialAnalysis(DateTime fromDate, DateTime toDate)
        {
            var sales = await _dataService.GetSalesByDateRangeAsync(fromDate, toDate);
            
            var totalRevenue = sales.Sum(s => s.TotalAmount);
            var totalCosts = sales.SelectMany(s => s.SaleItems).Sum(si => (si.Product?.PurchasePrice ?? 0) * si.Quantity);
            var netProfit = totalRevenue - totalCosts;
            var profitMargin = totalRevenue > 0 ? (netProfit / totalRevenue * 100) : 0;
            
            // Update summary cards
            var panel = tabFinancialAnalysis.Controls.OfType<Panel>().First();
            var panelCards = panel.Controls.OfType<Panel>().First();
            
            var lblRevenue = panelCards.Controls.OfType<Label>().ElementAt(0);
            lblRevenue.Text = $"إجمالي الإيرادات: {totalRevenue:N0} د.ع";
            
            var lblProfit = panelCards.Controls.OfType<Label>().ElementAt(1);
            lblProfit.Text = $"صافي الربح: {netProfit:N0} د.ع";
            
            var lblExpenses = panelCards.Controls.OfType<Label>().ElementAt(2);
            lblExpenses.Text = $"إجمالي التكاليف: {totalCosts:N0} د.ع";
            
            var lblMargin = panelCards.Controls.OfType<Label>().ElementAt(3);
            lblMargin.Text = $"هامش الربح: {profitMargin:F1}%";
            
            // Load monthly trends
            var monthlyData = sales
                .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
                .Select(g => new
                {
                    Month = $"{g.Key.Year}/{g.Key.Month:D2}",
                    Revenue = g.Sum(s => s.TotalAmount).ToString("N0"),
                    Costs = g.SelectMany(s => s.SaleItems).Sum(si => (si.Product?.PurchasePrice ?? 0) * si.Quantity).ToString("N0"),
                    NetProfit = (g.Sum(s => s.TotalAmount) - g.SelectMany(s => s.SaleItems).Sum(si => (si.Product?.PurchasePrice ?? 0) * si.Quantity)).ToString("N0"),
                    ProfitMargin = g.Sum(s => s.TotalAmount) > 0 ? 
                        (((g.Sum(s => s.TotalAmount) - g.SelectMany(s => s.SaleItems).Sum(si => (si.Product?.PurchasePrice ?? 0) * si.Quantity)) / g.Sum(s => s.TotalAmount)) * 100).ToString("F1") + "%" 
                        : "0%"
                })
                .OrderBy(x => x.Month)
                .ToList();
            
            var dgvTrends = panel.Controls.OfType<DataGridView>().First();
            dgvTrends.DataSource = monthlyData;
        }
    }
}