using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class SoldItemsForm : BaseForm
    {
        private List<Sale> _sales = new List<Sale>();
        private Sale? _selectedSale;
        
        // UI Controls
        private Panel panelTop;
        private Panel panelMain;
        private Panel panelSummary;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Button btnFilter;
        private Button btnRefresh;
        private Button btnDelete; // Add delete button
        private DataGridView dgvSales;
        private DataGridView dgvSaleItems;
        private Label lblTotalSales;
        private Label lblTotalAmount;
        private GroupBox gbSaleDetails;
        private GroupBox gbSaleItems;

        public SoldItemsForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "المبيعات والأصناف المباعة";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1400, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += SoldItemsForm_Load;
            
            CreateControls();
            LayoutControls();
        }
        
        private void CreateControls()
        {
            // Top panel for filters
            panelTop = new Panel 
            { 
                Dock = DockStyle.Top, 
                Height = 60, 
                BackColor = Color.White
            };
            
            // Summary panel
            panelSummary = new Panel 
            { 
                Dock = DockStyle.Bottom, 
                Height = 60, 
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White
            };
            
            // Main panel
            panelMain = new Panel { Dock = DockStyle.Fill };
            
            // Date filters
            dtpFromDate = new DateTimePicker
            {
                Location = new Point(90, 15),
                Size = new Size(150, 25),
                Value = DateTime.Today.AddDays(-30)
            };
            
            dtpToDate = new DateTimePicker
            {
                Location = new Point(330, 15),
                Size = new Size(150, 25),
                Value = DateTime.Today
            };
            
            btnFilter = new Button
            {
                Text = "🔍 تصفية",
                Location = new Point(500, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnRefresh = new Button
            {
                Text = "🔄 تحديث",
                Location = new Point(610, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            // Add delete button
            btnDelete = new Button
            {
                Text = "🗑️ حذف الفاتورة",
                Location = new Point(720, 15),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            // Sales grid
            gbSaleDetails = new GroupBox
            {
                Text = "فواتير المبيعات",
                Dock = DockStyle.Top,
                Height = 300,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            dgvSales = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            
            // Sale items grid
            gbSaleItems = new GroupBox
            {
                Text = "تفاصيل الأصناف المباعة",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            dgvSaleItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            
            // Summary labels
            lblTotalSales = new Label
            {
                Text = "إجمالي الفواتير: 0",
                Location = new Point(20, 15),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White
            };
            
            lblTotalAmount = new Label
            {
                Text = "إجمالي المبلغ: 0 د.ع",
                Location = new Point(250, 15),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White
            };
        }
        
        private void LayoutControls()
        {
            var lblFromDate = new Label { Text = "من تاريخ:", Location = new Point(20, 18), Size = new Size(60, 25) };
            var lblToDate = new Label { Text = "إلى تاريخ:", Location = new Point(260, 18), Size = new Size(60, 25) };
            
            panelTop.Controls.AddRange(new Control[] { lblFromDate, dtpFromDate, lblToDate, dtpToDate, btnFilter, btnRefresh, btnDelete });
            panelSummary.Controls.AddRange(new Control[] { lblTotalSales, lblTotalAmount });
            
            gbSaleDetails.Controls.Add(dgvSales);
            gbSaleItems.Controls.Add(dgvSaleItems);
            
            panelMain.Controls.Add(gbSaleItems);
            panelMain.Controls.Add(gbSaleDetails);
            
            this.Controls.Add(panelMain);
            this.Controls.Add(panelSummary);
            this.Controls.Add(panelTop);
            
            // Event handlers
            btnFilter.Click += async (s, e) => await LoadSalesByDateRange();
            btnRefresh.Click += async (s, e) => await LoadAllSales();
            btnDelete.Click += async (s, e) => await DeleteSelectedSale(); // Add delete handler
            dgvSales.SelectionChanged += DgvSales_SelectionChanged;
        }
        
        private async void SoldItemsForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetupDataGridViews();
                await LoadSalesByDateRange();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void SetupDataGridViews()
        {
            // Setup sales grid
            dgvSales.AutoGenerateColumns = false;
            dgvSales.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "InvoiceNumber", HeaderText = "رقم الفاتورة", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SaleDate", HeaderText = "التاريخ", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName", HeaderText = "العميل", Width = 150 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalAmount", HeaderText = "المبلغ (د.ع)", Width = 120 }
            });
            
            // Setup sale items grid
            dgvSaleItems.AutoGenerateColumns = false;
            dgvSaleItems.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "ProductNameArabic", HeaderText = "اسم المنتج", Width = 200 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "الكمية", Width = 80 },
                new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "سعر الوحدة (د.ع)", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalAmount", HeaderText = "المبلغ الإجمالي (د.ع)", Width = 150 }
            });
        }
        
        private async Task LoadAllSales()
        {
            dtpFromDate.Value = DateTime.Today.AddMonths(-3);
            dtpToDate.Value = DateTime.Today;
            await LoadSalesByDateRange();
        }
        
        private async Task LoadSalesByDateRange()
        {
            try
            {
                var fromDate = dtpFromDate.Value.Date;
                var toDate = dtpToDate.Value.Date.AddDays(1).AddTicks(-1);
                
                _sales = await _dataService.GetSalesByDateRangeAsync(fromDate, toDate);
                RefreshSalesGrid();
                UpdateSummary();
                
                dgvSaleItems.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المبيعات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void RefreshSalesGrid()
        {
            var salesData = _sales.Select(s => new
            {
                s.SaleId,
                s.InvoiceNumber,
                SaleDate = s.SaleDate.ToString("dd/MM/yyyy HH:mm"), // Show full date and time in Gregorian format
                CustomerName = s.Customer?.NameArabic ?? "عميل نقدي",
                TotalAmount = s.TotalAmount.ToString("N0")
            }).ToList();
            
            dgvSales.DataSource = salesData;
        }
        
        private void DgvSales_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSales.CurrentRow?.DataBoundItem != null)
            {
                var data = dgvSales.CurrentRow.DataBoundItem;
                var saleId = (int)data.GetType().GetProperty("SaleId")?.GetValue(data)!;
                _selectedSale = _sales.FirstOrDefault(s => s.SaleId == saleId);
                LoadSaleItems();
            }
        }
        
        private void LoadSaleItems()
        {
            if (_selectedSale == null)
            {
                dgvSaleItems.DataSource = null;
                return;
            }
            
            var saleItemsData = _selectedSale.SaleItems.Select(si => new
            {
                ProductNameArabic = si.Product?.NameArabic ?? "منتج غير معروف",
                si.Quantity,
                UnitPrice = si.UnitPrice.ToString("N0"),
                TotalAmount = si.TotalAmount.ToString("N0")
            }).ToList();
            
            dgvSaleItems.DataSource = saleItemsData;
        }
        
        private void UpdateSummary()
        {
            var totalSales = _sales.Count;
            var totalAmount = _sales.Sum(s => s.TotalAmount);
            
            lblTotalSales.Text = $"إجمالي الفواتير: {totalSales:N0}";
            lblTotalAmount.Text = $"إجمالي المبلغ: {totalAmount:N0} د.ع";
        }
        
        // Add delete functionality
        private async Task DeleteSelectedSale()
        {
            if (_selectedSale == null)
            {
                MessageBox.Show("الرجاء اختيار فاتورة لحذفها", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var result = MessageBox.Show($"هل أنت متأكد من حذف الفاتورة {_selectedSale.InvoiceNumber}؟\nلا يمكن التراجع عن هذا الإجراء.", 
                "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);
                
            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = await _dataService.DeleteSaleAsync(_selectedSale.SaleId);
                    if (success)
                    {
                        MessageBox.Show("تم حذف الفاتورة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Refresh the sales list
                        await LoadSalesByDateRange();
                        _selectedSale = null;
                        dgvSaleItems.DataSource = null;
                    }
                    else
                    {
                        MessageBox.Show("فشل في حذف الفاتورة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء حذف الفاتورة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}