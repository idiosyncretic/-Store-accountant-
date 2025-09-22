using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class ProductForm : BaseForm
    {
        private List<Product> _products = new List<Product>();
        private List<Category> _categories = new List<Category>();
        private Product? _selectedProduct;
        
        // UI Controls
        private Panel panelTop;
        private Panel panelLeft;
        private Panel panelRight;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private DataGridView dgvProducts;
        private GroupBox gbProductDetails;
        private TextBox txtName;
        // Removed txtNameArabic as per user request
        private TextBox txtDescription;
        private NumericUpDown nudSellingPrice;
        private NumericUpDown nudStockQuantity;
        private ComboBox cmbCategory;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        public ProductForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "إدارة المنتجات";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += ProductForm_Load;
            
            CreateControls();
            LayoutControls();
        }
        
        private void CreateControls()
        {
            // Main panels
            panelTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            panelLeft = new Panel { Dock = DockStyle.Left, Width = 800 };
            panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            
            // Search and action controls - Improved spacing
            txtSearch = new TextBox
            {
                Location = new Point(20, 25),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "البحث في المنتجات..."
            };
            
            btnSearch = new Button
            {
                Text = "🔍 بحث",
                Location = new Point(230, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnAdd = new Button
            {
                Text = "➕ إضافة",
                Location = new Point(340, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnEdit = new Button
            {
                Text = "✏️ تعديل",
                Location = new Point(450, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnDelete = new Button
            {
                Text = "🗑️ حذف",
                Location = new Point(560, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnRefresh = new Button
            {
                Text = "🔄 تحديث",
                Location = new Point(670, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            var btnCategories = new Button
            {
                Text = "📂 إدارة الفئات",
                Location = new Point(780, 25),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            // DataGridView
            dgvProducts = new DataGridView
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
            
            // Product details
            gbProductDetails = new GroupBox
            {
                Text = "تفاصيل المنتج",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(10)
            };
            
            CreateProductDetailsControls();
        }
        
        private void CreateProductDetailsControls()
        {
            txtName = new TextBox { 
                Location = new Point(50, 50), 
                Size = new Size(250, 25), 
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "اكتب اسم المنتج مثل: هاتف ذكي، لابتوب، قميص (مطلوب)"
            };
            
            // Description field
            txtDescription = new TextBox 
            { 
                Location = new Point(50, 85), 
                Size = new Size(250, 60),
                Multiline = true,
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "اكتب وصف المنتج والمواصفات والمميزات\nمثل: هاتف ذكي بشاشة 6 بوصة، كاميرا 48 ميجا (اختياري)"
            };
            
            nudSellingPrice = new NumericUpDown 
            { 
                Location = new Point(50, 155), 
                Size = new Size(250, 25),
                DecimalPlaces = 0,
                Maximum = 999999,
                Minimum = 0,
                Value = 1000,
                Font = new Font("Segoe UI", 10F),
                ThousandsSeparator = true,
                Increment = 500
            };
            
            nudStockQuantity = new NumericUpDown 
            { 
                Location = new Point(50, 190), 
                Size = new Size(250, 25),
                Maximum = 999999,
                Minimum = 0,
                Value = 10,
                Font = new Font("Segoe UI", 10F),
                Increment = 5
            };
            
            cmbCategory = new ComboBox
            {
                Location = new Point(50, 225),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            
            chkIsActive = new CheckBox
            {
                Text = "المنتج نشط",
                Location = new Point(50, 260),
                Checked = true,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnSave = new Button
            {
                Text = "💾 حفظ",
                Location = new Point(50, 295),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnCancel = new Button
            {
                Text = "❌ إلغاء",
                Location = new Point(160, 295),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            // Add clear field titles and descriptions
            var lblName = new Label 
            { 
                Text = "اسم المنتج *:", 
                Location = new Point(320, 50), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var lblNameDesc = new Label 
            { 
                Text = "أدخل اسم المنتج الذي سيظهر في الفواتير", 
                Location = new Point(320, 70), 
                Size = new Size(200, 15),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            
            var lblDescription = new Label 
            { 
                Text = "وصف المنتج:", 
                Location = new Point(320, 85), 
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var lblDescDesc = new Label 
            { 
                Text = "وصف تفصيلي للمنتج (اختياري)", 
                Location = new Point(320, 105), 
                Size = new Size(180, 15),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            
            var lblPrice = new Label 
            { 
                Text = "سعر البيع (دينار عراقي) *:", 
                Location = new Point(320, 155), 
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var lblPriceDesc = new Label 
            { 
                Text = "السعر الذي سيبيع به المنتج للعملاء", 
                Location = new Point(320, 175), 
                Size = new Size(200, 15),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            
            var lblStock = new Label 
            { 
                Text = "الكمية الحالية في المخزون *:", 
                Location = new Point(320, 190), 
                Size = new Size(170, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var lblStockDesc = new Label 
            { 
                Text = "عدد القطع المتوفرة حالياً في المتجر", 
                Location = new Point(320, 210), 
                Size = new Size(200, 15),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            
            var lblCategory = new Label 
            { 
                Text = "فئة المنتج *:", 
                Location = new Point(320, 225), 
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var lblCatDesc = new Label 
            { 
                Text = "اختر التصنيف المناسب للمنتج", 
                Location = new Point(320, 245), 
                Size = new Size(200, 15),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            
            var lblRequired = new Label 
            { 
                Text = "* الحقول المطلوبة", 
                Location = new Point(50, 340), 
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(231, 76, 60)
            };
            
            var lblInstructions = new Label 
            { 
                Text = "تعليمات: املأ اسم المنتج وسعر البيع والكمية والفئة ثم اضغط حفظ", 
                Location = new Point(50, 365), 
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(52, 152, 219)
            };
            
            gbProductDetails.Controls.AddRange(new Control[] {
                lblName, lblNameDesc, txtName,
                lblDescription, lblDescDesc, txtDescription, 
                lblPrice, lblPriceDesc, nudSellingPrice, 
                lblStock, lblStockDesc, nudStockQuantity, 
                lblCategory, lblCatDesc, cmbCategory, 
                chkIsActive, btnSave, btnCancel, lblRequired, lblInstructions
            });
            
            SetEditMode(false);
        }
        
        private void LayoutControls()
        {
            var btnCategories = new Button
            {
                Text = "📂 إدارة الفئات",
                Location = new Point(790, 25),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            panelTop.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit, btnDelete, btnRefresh, btnCategories });
            panelLeft.Controls.Add(dgvProducts);
            panelRight.Controls.Add(gbProductDetails);
            
            this.Controls.Add(panelRight);
            this.Controls.Add(panelLeft);
            this.Controls.Add(panelTop);
            
            // Event handlers
            btnSearch.Click += async (s, e) => await SearchProducts();
            btnRefresh.Click += async (s, e) => await LoadProducts();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            btnCategories.Click += BtnCategories_Click;
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
        }
        
        private async void ProductForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadCategories();
                await LoadProducts();
                SetupDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private async Task LoadCategories()
        {
            _categories = await _dataService.GetAllCategoriesAsync();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new { Text = "-- اختر الفئة --", Value = 0 });
            
            if (_categories.Any())
            {
                foreach (var category in _categories)
                {
                    cmbCategory.Items.Add(new { Text = category.NameArabic ?? category.Name, Value = category.CategoryId });
                }
            }
            else
            {
                // If no categories exist, show message and disable category selection
                cmbCategory.Items.Add(new { Text = "لا توجد فئات - قم بإضافة فئة أولاً", Value = -1 });
            }
            
            cmbCategory.DisplayMember = "Text";
            cmbCategory.ValueMember = "Value";
            cmbCategory.SelectedIndex = 0;
        }
        
        private async Task LoadProducts()
        {
            _products = await _dataService.GetAllProductsAsync();
            RefreshGrid();
        }
        
        private void SetupDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            
            dgvProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "اسم المنتج", Width = 200 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "الفئة", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SellingPrice", HeaderText = "السعر (د.ع)", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "المخزون", Width = 70 },
                new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "نشط", Width = 50 }
            });
        }
        
        private void RefreshGrid()
        {
            dgvProducts.DataSource = _products.Select(p => new
            {
                p.ProductId,
                p.Name,
                CategoryName = p.Category?.NameArabic ?? "غير محدد",
                p.SellingPrice,
                p.StockQuantity,
                p.IsActive
            }).ToList();
        }
        
        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow?.DataBoundItem != null)
            {
                var data = dgvProducts.CurrentRow.DataBoundItem;
                var productId = (int)data.GetType().GetProperty("ProductId")?.GetValue(data)!;
                _selectedProduct = _products.FirstOrDefault(p => p.ProductId == productId);
                LoadProductDetails();
            }
        }
        
        private void LoadProductDetails()
        {
            if (_selectedProduct == null) return;
            
            txtName.Text = _selectedProduct.Name;
            txtDescription.Text = _selectedProduct.Description;
            nudSellingPrice.Value = _selectedProduct.SellingPrice;
            nudStockQuantity.Value = _selectedProduct.StockQuantity;
            chkIsActive.Checked = _selectedProduct.IsActive;
            
            var categoryItem = cmbCategory.Items.Cast<dynamic>()
                .FirstOrDefault(item => item.Value == _selectedProduct.CategoryId);
            if (categoryItem != null)
                cmbCategory.SelectedItem = categoryItem;
        }
        
        private void SetEditMode(bool editing)
        {
            txtName.Enabled = editing;
            txtDescription.Enabled = editing;
            nudSellingPrice.Enabled = editing;
            nudStockQuantity.Enabled = editing;
            cmbCategory.Enabled = editing;
            chkIsActive.Enabled = editing;
            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;
        }
        
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            _selectedProduct = null;
            ClearForm();
            SetEditMode(true);
            txtName.Focus();
        }
        
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedProduct != null)
            {
                SetEditMode(true);
                txtName.Focus();
            }
        }
        
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            
            var result = MessageBox.Show($"هل تريد حذف المنتج '{_selectedProduct.Name}'؟",
                "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                var success = await _dataService.DeleteProductAsync(_selectedProduct.ProductId);
                if (success)
                {
                    MessageBox.Show("تم حذف المنتج بنجاح", "نجح");
                    await LoadProducts();
                    ClearForm();
                }
            }
        }
        
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            
            try
            {
                var product = _selectedProduct ?? new Product();
                product.Name = txtName.Text.Trim();
                product.NameArabic = txtName.Text.Trim(); // Use same value for both fields
                product.Description = txtDescription.Text.Trim();
                product.SellingPrice = nudSellingPrice.Value;
                product.PurchasePrice = nudSellingPrice.Value * 0.7m; // Default 30% margin
                product.StockQuantity = (int)nudStockQuantity.Value;
                product.IsActive = chkIsActive.Checked;
                product.CategoryId = ((dynamic)cmbCategory.SelectedItem).Value;
                
                // Generate SKU if new product
                if (_selectedProduct == null)
                {
                    product.SKU = $"PRD{DateTime.Now.Ticks.ToString().Substring(8)}";
                    product.Barcode = product.SKU;
                    product.Unit = "قطعة";
                    product.MinStockLevel = 5;
                }
                
                bool success;
                if (_selectedProduct == null)
                {
                    success = await _dataService.AddProductAsync(product);
                }
                else
                {
                    success = await _dataService.UpdateProductAsync(product);
                }
                
                if (success)
                {
                    MessageBox.Show("تم حفظ المنتج بنجاح", "نجح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    await LoadProducts();
                    SetEditMode(false);
                }
                else
                {
                    MessageBox.Show("فشل في حفظ المنتج", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            SetEditMode(false);
            LoadProductDetails();
        }
        
        private bool ValidateForm()
        {
            var errors = new List<string>();
            
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errors.Add("يرجى إدخال اسم المنتج - هذا الحقل مطلوب");
            }
            
            if (cmbCategory.SelectedIndex <= 0)
            {
                if (!_categories.Any())
                {
                    errors.Add("يرجى إضافة فئة أولاً قبل إضافة المنتج - اضغط على 'إدارة الفئات'");
                }
                else
                {
                    errors.Add("يرجى اختيار فئة المنتج من القائمة المنسدلة");
                }
            }
            
            if (nudSellingPrice.Value <= 0)
            {
                errors.Add("يرجى إدخال سعر البيع - يجب أن يكون أكبر من صفر");
            }
            
            if (nudStockQuantity.Value < 0)
            {
                errors.Add("يرجى إدخال كمية المخزون - لا يمكن أن تكون سالبة");
            }
            
            if (errors.Any())
            {
                var errorMessage = "يرجى تصحيح الأخطاء التالية:\n\n" + string.Join("\n• ", errors.Select((e, i) => $"{i + 1}. {e}"));
                MessageBox.Show(errorMessage, "تحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return false;
            }
            
            // Name validation passed - product name is required
            
            return true;
        }
        
        private void ClearForm()
        {
            txtName.Clear();
            txtDescription.Clear();
            nudSellingPrice.Value = nudSellingPrice.Maximum > 1000 ? 1000 : nudSellingPrice.Maximum;
            nudStockQuantity.Value = nudStockQuantity.Maximum > 10 ? 10 : nudStockQuantity.Maximum;
            chkIsActive.Checked = true;
            cmbCategory.SelectedIndex = 0;
        }
        
        private async Task SearchProducts()
        {
            var searchTerm = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchTerm))
            {
                await LoadProducts();
                return;
            }
            
            _products = _products.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                (p.NameArabic?.ToLower().Contains(searchTerm) ?? false)
            ).ToList();
            
            RefreshGrid();
        }
        
        private void BtnCategories_Click(object sender, EventArgs e)
        {
            var categoryForm = new CategoryForm(_dataService);
            categoryForm.ShowDialog();
            // Reload categories after category form is closed
            _ = LoadCategories();
        }
    }
}