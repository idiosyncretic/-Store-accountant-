using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class SearchIndexForm : BaseForm
    {
        private List<Product> _products = new List<Product>();
        
        // UI Controls
        private Panel panelTop;
        private Panel panelMain;
        private GroupBox gbSearchCriteria;
        private GroupBox gbResults;
        private TextBox txtSearchTerm;
        private ComboBox cmbSearchType;
        private ComboBox cmbCategory;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private CheckBox chkDateFilter;
        private Button btnSearch;
        private Button btnClear;
        private Button btnExport;
        private DataGridView dgvResults;
        private Label lblResultCount;

        public SearchIndexForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "البحث المتقدم وفهرسة المواد";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += SearchIndexForm_Load;
            
            CreateControls();
            LayoutControls();
        }
        
        private void CreateControls()
        {
            // Main panels
            panelTop = new Panel 
            { 
                Dock = DockStyle.Top, 
                Height = 200, 
                BackColor = Color.White,
                Padding = new Padding(10)
            };
            
            panelMain = new Panel { Dock = DockStyle.Fill };
            
            // Search criteria groupbox
            gbSearchCriteria = new GroupBox
            {
                Text = "معايير البحث",
                Location = new Point(10, 10),
                Size = new Size(panelTop.Width - 40, 180),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            // Search controls
            var lblSearchTerm = new Label
            {
                Text = "مصطلح البحث:",
                Location = new Point(20, 30),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            txtSearchTerm = new TextBox
            {
                Location = new Point(130, 30),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "ادخل كلمة البحث..."
            };
            
            var lblSearchType = new Label
            {
                Text = "نوع البحث:",
                Location = new Point(350, 30),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            cmbSearchType = new ComboBox
            {
                Location = new Point(440, 30),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            
            var lblCategory = new Label
            {
                Text = "الفئة:",
                Location = new Point(20, 70),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            cmbCategory = new ComboBox
            {
                Location = new Point(130, 70),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            
            chkDateFilter = new CheckBox
            {
                Text = "تصفية حسب التاريخ:",
                Location = new Point(350, 70),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            var lblFromDate = new Label
            {
                Text = "من:",
                Location = new Point(20, 110),
                Size = new Size(30, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            dtpFromDate = new DateTimePicker
            {
                Location = new Point(60, 110),
                Size = new Size(150, 25),
                Value = DateTime.Today.AddMonths(-1),
                Enabled = false
            };
            
            var lblToDate = new Label
            {
                Text = "إلى:",
                Location = new Point(230, 110),
                Size = new Size(30, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            dtpToDate = new DateTimePicker
            {
                Location = new Point(270, 110),
                Size = new Size(150, 25),
                Value = DateTime.Today,
                Enabled = false
            };
            
            btnSearch = new Button
            {
                Text = "🔍 بحث",
                Location = new Point(450, 110),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            btnClear = new Button
            {
                Text = "🗑️ مسح",
                Location = new Point(560, 110),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnExport = new Button
            {
                Text = "📄 تصدير",
                Location = new Point(670, 110),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            // Results groupbox
            gbResults = new GroupBox
            {
                Text = "نتائج البحث",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(10)
            };
            
            dgvResults = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            
            lblResultCount = new Label
            {
                Text = "عدد النتائج: 0",
                Location = new Point(10, gbResults.Height - 40),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White
            };
        }
        
        private void LayoutControls()
        {
            gbSearchCriteria.Controls.AddRange(new Control[] {
                new Label { Text = "مصطلح البحث:", Location = new Point(20, 30), Size = new Size(100, 25), Font = new Font("Segoe UI", 10F) },
                txtSearchTerm,
                new Label { Text = "نوع البحث:", Location = new Point(350, 30), Size = new Size(80, 25), Font = new Font("Segoe UI", 10F) },
                cmbSearchType,
                new Label { Text = "الفئة:", Location = new Point(20, 70), Size = new Size(80, 25), Font = new Font("Segoe UI", 10F) },
                cmbCategory,
                chkDateFilter,
                new Label { Text = "من:", Location = new Point(20, 110), Size = new Size(30, 25), Font = new Font("Segoe UI", 10F) },
                dtpFromDate,
                new Label { Text = "إلى:", Location = new Point(230, 110), Size = new Size(30, 25), Font = new Font("Segoe UI", 10F) },
                dtpToDate,
                btnSearch, btnClear, btnExport
            });
            
            panelTop.Controls.Add(gbSearchCriteria);
            
            gbResults.Controls.Add(dgvResults);
            gbResults.Controls.Add(lblResultCount);
            
            panelMain.Controls.Add(gbResults);
            
            this.Controls.Add(panelMain);
            this.Controls.Add(panelTop);
            
            // Event handlers
            chkDateFilter.CheckedChanged += ChkDateFilter_CheckedChanged;
            btnSearch.Click += BtnSearch_Click;
            btnClear.Click += BtnClear_Click;
            btnExport.Click += BtnExport_Click;
            txtSearchTerm.KeyPress += TxtSearchTerm_KeyPress;
        }
        
        private async void SearchIndexForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetupComboBoxes();
                SetupDataGridView();
                await LoadAllProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void SetupComboBoxes()
        {
            // Search type options
            cmbSearchType.Items.AddRange(new object[]
            {
                new { Text = "البحث في الاسم", Value = "name" },
                new { Text = "البحث في الباركود", Value = "barcode" },
                new { Text = "البحث في رمز المنتج", Value = "sku" },
                new { Text = "البحث في الوصف", Value = "description" },
                new { Text = "البحث الشامل", Value = "all" }
            });
            cmbSearchType.DisplayMember = "Text";
            cmbSearchType.ValueMember = "Value";
            cmbSearchType.SelectedIndex = 4; // البحث الشامل
            
            // Categories
            cmbCategory.Items.Add(new { Text = "جميع الفئات", Value = 0 });
            cmbCategory.DisplayMember = "Text";
            cmbCategory.ValueMember = "Value";
            cmbCategory.SelectedIndex = 0;
        }
        
        private async void LoadCategories()
        {
            var categories = await _dataService.GetAllCategoriesAsync();
            foreach (var category in categories)
            {
                cmbCategory.Items.Add(new { Text = category.NameArabic ?? category.Name, Value = category.CategoryId });
            }
        }
        
        private void SetupDataGridView()
        {
            dgvResults.AutoGenerateColumns = false;
            dgvResults.Columns.Clear();
            
            dgvResults.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "اسم المنتج", Width = 150 },
                new DataGridViewTextBoxColumn { DataPropertyName = "NameArabic", HeaderText = "الاسم بالعربية", Width = 150 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SKU", HeaderText = "رمز المنتج", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "الباركود", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "الفئة", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SellingPrice", HeaderText = "السعر (د.ع)", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "المخزون", Width = 80 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CreatedDate", HeaderText = "تاريخ الإضافة", Width = 120 }
            });
        }
        
        private async Task LoadAllProducts()
        {
            _products = await _dataService.GetAllProductsAsync();
            LoadCategories();
            DisplayResults(_products);
        }
        
        private void DisplayResults(List<Product> products)
        {
            var resultsData = products.Select(p => new
            {
                p.ProductId,
                p.Name,
                p.NameArabic,
                p.SKU,
                p.Barcode,
                CategoryName = p.Category?.NameArabic ?? "غير محدد",
                SellingPrice = p.SellingPrice.ToString("N0"),
                p.StockQuantity,
                CreatedDate = p.CreatedDate.ToString("yyyy/MM/dd")
            }).ToList();
            
            dgvResults.DataSource = resultsData;
            lblResultCount.Text = $"عدد النتائج: {products.Count:N0}";
        }
        
        private void ChkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            dtpFromDate.Enabled = chkDateFilter.Checked;
            dtpToDate.Enabled = chkDateFilter.Checked;
        }
        
        private void TxtSearchTerm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnSearch_Click(sender, e);
            }
        }
        
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }
        
        private void PerformSearch()
        {
            var searchTerm = txtSearchTerm.Text.Trim().ToLower();
            var searchTypeItem = (dynamic)cmbSearchType.SelectedItem;
            var searchType = searchTypeItem.Value.ToString();
            var categoryItem = (dynamic)cmbCategory.SelectedItem;
            var categoryId = (int)categoryItem.Value;
            
            var filteredProducts = _products.AsEnumerable();
            
            // Filter by search term
            if (!string.IsNullOrEmpty(searchTerm))
            {
                filteredProducts = searchType switch
                {
                    "name" => filteredProducts.Where(p => p.Name.ToLower().Contains(searchTerm) || p.NameArabic.ToLower().Contains(searchTerm)),
                    "barcode" => filteredProducts.Where(p => p.Barcode.ToLower().Contains(searchTerm)),
                    "sku" => filteredProducts.Where(p => p.SKU.ToLower().Contains(searchTerm)),
                    "description" => filteredProducts.Where(p => p.Description.ToLower().Contains(searchTerm)),
                    "all" => filteredProducts.Where(p => 
                        p.Name.ToLower().Contains(searchTerm) ||
                        p.NameArabic.ToLower().Contains(searchTerm) ||
                        p.SKU.ToLower().Contains(searchTerm) ||
                        p.Barcode.ToLower().Contains(searchTerm) ||
                        p.Description.ToLower().Contains(searchTerm)),
                    _ => filteredProducts
                };
            }
            
            // Filter by category
            if (categoryId > 0)
            {
                filteredProducts = filteredProducts.Where(p => p.CategoryId == categoryId);
            }
            
            // Filter by date
            if (chkDateFilter.Checked)
            {
                var fromDate = dtpFromDate.Value.Date;
                var toDate = dtpToDate.Value.Date.AddDays(1).AddTicks(-1);
                filteredProducts = filteredProducts.Where(p => p.CreatedDate >= fromDate && p.CreatedDate <= toDate);
            }
            
            var results = filteredProducts.ToList();
            DisplayResults(results);
        }
        
        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtSearchTerm.Clear();
            cmbSearchType.SelectedIndex = 4;
            cmbCategory.SelectedIndex = 0;
            chkDateFilter.Checked = false;
            dtpFromDate.Value = DateTime.Today.AddMonths(-1);
            dtpToDate.Value = DateTime.Today;
            
            DisplayResults(_products);
        }
        
        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    FileName = $"نتائج_البحث_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };
                
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(saveDialog.FileName);
                    MessageBox.Show("تم تصدير البيانات بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تصدير البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void ExportToCsv(string filePath)
        {
            using var writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8);
            
            // Write header
            writer.WriteLine("اسم المنتج,الاسم بالعربية,رمز المنتج,الباركود,الفئة,السعر,المخزون,تاريخ الإضافة");
            
            // Write data
            if (dgvResults.DataSource is List<object> data)
            {
                foreach (var item in data)
                {
                    var type = item.GetType();
                    var name = type.GetProperty("Name")?.GetValue(item) ?? "";
                    var nameArabic = type.GetProperty("NameArabic")?.GetValue(item) ?? "";
                    var sku = type.GetProperty("SKU")?.GetValue(item) ?? "";
                    var barcode = type.GetProperty("Barcode")?.GetValue(item) ?? "";
                    var category = type.GetProperty("CategoryName")?.GetValue(item) ?? "";
                    var price = type.GetProperty("SellingPrice")?.GetValue(item) ?? "";
                    var stock = type.GetProperty("StockQuantity")?.GetValue(item) ?? "";
                    var date = type.GetProperty("CreatedDate")?.GetValue(item) ?? "";
                    
                    writer.WriteLine($"{name},{nameArabic},{sku},{barcode},{category},{price},{stock},{date}");
                }
            }
        }
    }
}