using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing.Printing;
using System.Text;
using MaterialSkin;
using MaterialSkin.Controls;

namespace StoreAccountant.Forms
{
    public partial class SalesForm : MaterialForm
    {
        private readonly JsonDataService _dataService;
        private List<Product> _products = new List<Product>();
        private List<Customer> _customers = new List<Customer>();
        private List<SaleItem> _saleItems = new List<SaleItem>();
        private Label _lblSaleItemsTitle;
        
        // UI Controls
        private MaterialComboBox cmbCustomer;
        private MaterialComboBox cmbProduct;
        private MaterialTextBox txtProductSearch;
        private MaterialComboBox cmbCategory;
        private NumericUpDown nudQuantity;
        private DataGridView dgvSaleItems;
        private MaterialLabel lblSubtotal;
        private MaterialLabel lblTotal;
        private NumericUpDown nudDiscount;
        private MaterialComboBox cmbPaymentMethod;
        private MaterialButton btnSave;
        private MaterialButton btnCancel;
        private MaterialButton btnPrint;
        private MaterialButton btnDelete;
        private PrintDocument printDocument;
        private Sale? _lastSavedSale;
        private TextBox txtNotes;
        private MaterialLabel lblSaleId;

        // Multipliers for responsive layout
        private float _horizontalMultiplier = 1.0f;
        private float _verticalMultiplier = 1.0f;
        
        // Base dimensions
        private const int BASE_MARGIN = 20;
        private const int BASE_SPACING = 10;
        private const int BASE_CONTROL_HEIGHT = 30;
        private const int BASE_BUTTON_WIDTH = 100;
        private const int BASE_BUTTON_HEIGHT = 35;

        public SalesForm(JsonDataService dataService)
        {
            _dataService = dataService;
            InitializeComponent();
            
            // Initialize MaterialSkin theme
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700, Primary.Blue500,
                Accent.Blue400, TextShade.WHITE);
        }

        private void InitializeComponent()
        {
            this.Text = "نظام المبيعات";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += SalesForm_Load;
            
            // Set up responsive layout
            this.Resize += SalesForm_Resize;
            
            CreateControls();
            AdjustMultipliers();
        }
        
        // Helper methods for scaling with multipliers
        private int ScaleHorizontal(int value)
        {
            return (int)(value * _horizontalMultiplier);
        }
        
        private int ScaleVertical(int value)
        {
            return (int)(value * _verticalMultiplier);
        }
        
        private Size ScaleSize(int width, int height)
        {
            return new Size(ScaleHorizontal(width), ScaleVertical(height));
        }
        
        private Point ScalePoint(int x, int y)
        {
            return new Point(ScaleHorizontal(x), ScaleVertical(y));
        }
        
        // Method to adjust multipliers based on form size
        private void AdjustMultipliers()
        {
            // Base multipliers
            _horizontalMultiplier = 1.0f;
            _verticalMultiplier = 1.0f;
            
            // Adjust based on form size
            if (this.Width > 1600)
            {
                _horizontalMultiplier = 1.3f;
            }
            else if (this.Width < 1000)
            {
                _horizontalMultiplier = 0.8f;
            }
            
            if (this.Height > 900)
            {
                _verticalMultiplier = 1.3f;
            }
            else if (this.Height < 700)
            {
                _verticalMultiplier = 0.8f;
            }
        }
        
        // Event handler for form resize
        private void SalesForm_Resize(object sender, EventArgs e)
        {
            AdjustMultipliers();
            // Could add more dynamic adjustments here if needed
        }
        
        private void CreateControls()
        {
            // Main panels - RTL layout with MaterialSkin styling
            var panelTop = new Panel { Dock = DockStyle.Top, Height = ScaleVertical(220), BackColor = Color.White, Padding = new Padding(ScaleHorizontal(BASE_MARGIN)) };
            var panelMain = new Panel { Dock = DockStyle.Fill };
            var panelRight = new Panel { Dock = DockStyle.Right, Width = ScaleHorizontal(420), BackColor = Color.White, Padding = new Padding(ScaleHorizontal(15)) };
            var panelLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(ScaleHorizontal(10)) };
            var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = ScaleVertical(80), BackColor = Color.White, Padding = new Padding(ScaleHorizontal(BASE_MARGIN)) };
            
            // Sale ID display - Top left
            var lblSaleIdLabel = new MaterialLabel 
            { 
                Text = "رقم البيع:", 
                Location = new Point(ScaleHorizontal(10), ScaleVertical(10)), 
                Size = ScaleSize(80, 25), 
                Font = new Font("Segoe UI", 11F, FontStyle.Bold), 
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblSaleId = new MaterialLabel 
            { 
                Text = "جديد", 
                Location = new Point(ScaleHorizontal(100), ScaleVertical(10)), 
                Size = ScaleSize(100, 25), 
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(52, 152, 219),
                TextAlign = ContentAlignment.MiddleLeft
            };
            
            // Customer selection - Top right area
            var lblCustomer = new MaterialLabel { Text = "العميل:", Location = new Point(ScaleHorizontal(400), ScaleVertical(10)), Size = ScaleSize(60, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            cmbCustomer = new MaterialComboBox { Location = new Point(ScaleHorizontal(470), ScaleVertical(10)), Size = ScaleSize(200, BASE_CONTROL_HEIGHT), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            var btnAddCustomer = new MaterialButton { Text = "+", Location = new Point(ScaleHorizontal(680), ScaleVertical(10)), Size = ScaleSize(30, BASE_CONTROL_HEIGHT), Type = MaterialButton.MaterialButtonType.Contained, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            
            // Product selection section title
            var lblProductSection = new MaterialLabel { Text = "إضافة منتج للفاتورة", Location = new Point(ScaleHorizontal(10), ScaleVertical(60)), Size = ScaleSize(200, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), TextAlign = ContentAlignment.MiddleLeft };
            
            // Instruction label
            var lblInstruction = new MaterialLabel { 
                Text = "اختر المنتج والكمية ثم اضغط 'إضافة المنتج'", 
                Location = new Point(ScaleHorizontal(10), ScaleVertical(90)), 
                Size = ScaleSize(400, 25), 
                Font = new Font("Segoe UI", 9F, FontStyle.Italic), 
                ForeColor = Color.FromArgb(52, 152, 219),
                TextAlign = ContentAlignment.MiddleLeft
            };
            
            // Controls arranged horizontally in rows
            // First row: Category and Search
            var lblCategory = new MaterialLabel { Text = "الفئة:", Location = new Point(ScaleHorizontal(10), ScaleVertical(130)), Size = ScaleSize(50, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            cmbCategory = new MaterialComboBox { Location = new Point(ScaleHorizontal(70), ScaleVertical(130)), Size = ScaleSize(120, BASE_CONTROL_HEIGHT), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            
            var lblProductSearch = new MaterialLabel { Text = "البحث:", Location = new Point(ScaleHorizontal(210), ScaleVertical(130)), Size = ScaleSize(50, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            txtProductSearch = new MaterialTextBox { Location = new Point(ScaleHorizontal(270), ScaleVertical(130)), Size = ScaleSize(160, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), Hint = "ابحث عن منتج..." };
            
            // Second row: Product, Quantity, and Add button
            var lblProduct = new MaterialLabel { Text = "المنتج:", Location = new Point(ScaleHorizontal(10), ScaleVertical(180)), Size = ScaleSize(60, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            cmbProduct = new MaterialComboBox { Location = new Point(ScaleHorizontal(80), ScaleVertical(180)), Size = ScaleSize(260, BASE_CONTROL_HEIGHT), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            
            var lblQuantity = new MaterialLabel { Text = "الكمية:", Location = new Point(ScaleHorizontal(360), ScaleVertical(180)), Size = ScaleSize(50, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            nudQuantity = new NumericUpDown { Location = new Point(ScaleHorizontal(420), ScaleVertical(180)), Size = ScaleSize(70, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), Minimum = 1, Maximum = 9999, Value = 1 };
            
            var btnAddProduct = new MaterialButton { 
                Text = "إضافة المنتج ➤", 
                Location = new Point(ScaleHorizontal(510), ScaleVertical(180)), 
                Size = ScaleSize(150, BASE_BUTTON_HEIGHT), 
                Type = MaterialButton.MaterialButtonType.Contained,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnAddProduct.Click += BtnAddProduct_Click;
            
            panelTop.Controls.AddRange(new Control[] { lblSaleIdLabel, lblSaleId, lblCustomer, cmbCustomer, btnAddCustomer, lblProductSection, lblInstruction, lblCategory, cmbCategory, lblProductSearch, txtProductSearch, lblProduct, cmbProduct, lblQuantity, nudQuantity, btnAddProduct });
            
            // Sale items grid (left side)
            dgvSaleItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                ReadOnly = true
            };
            SetupGrid();
            
            var lblSaleItems = new Label { Text = "عناصر الفاتورة (لا توجد منتجات - اضغط 'إضافة المنتج')", Dock = DockStyle.Top, Height = ScaleVertical(35), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(231, 76, 60), TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, ScaleVertical(10), 0, 0) };
            _lblSaleItemsTitle = lblSaleItems; // Store reference for later updates
            panelLeft.Controls.Add(dgvSaleItems);
            panelLeft.Controls.Add(lblSaleItems);
            
            // Totals and payment (right side)
            CreatePaymentControls(panelRight);
            
            // Bottom buttons - Arrange horizontally
            int buttonStartX = ScaleHorizontal(20);
            btnSave = new MaterialButton { Text = "💾 حفظ الفاتورة", Location = new Point(buttonStartX, ScaleVertical(20)), Size = ScaleSize(150, BASE_BUTTON_HEIGHT), Type = MaterialButton.MaterialButtonType.Contained, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnPrint = new MaterialButton { Text = "🖨️ طباعة", Location = new Point(buttonStartX + ScaleHorizontal(160), ScaleVertical(20)), Size = ScaleSize(100, BASE_BUTTON_HEIGHT), Type = MaterialButton.MaterialButtonType.Contained, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Enabled = false };
            btnDelete = new MaterialButton { Text = "🗑️ حذف البيع", Location = new Point(buttonStartX + ScaleHorizontal(270), ScaleVertical(20)), Size = ScaleSize(120, BASE_BUTTON_HEIGHT), Type = MaterialButton.MaterialButtonType.Contained, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Enabled = false };
            btnCancel = new MaterialButton { Text = "❌ إلغاء", Location = new Point(buttonStartX + ScaleHorizontal(400), ScaleVertical(20)), Size = ScaleSize(100, BASE_BUTTON_HEIGHT), Type = MaterialButton.MaterialButtonType.Contained, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            
            // Add event handlers
            btnSave.Click += BtnSave_Click;
            btnPrint.Click += BtnPrint_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
            
            panelBottom.Controls.AddRange(new Control[] { btnSave, btnPrint, btnDelete, btnCancel });
            
            panelMain.Controls.Add(panelLeft);
            panelMain.Controls.Add(panelRight);
            this.Controls.Add(panelMain);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);
            
            // Event handlers
            txtProductSearch.TextChanged += TxtProductSearch_TextChanged;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;
            cmbCustomer.SelectedIndexChanged += CmbCustomer_SelectedIndexChanged;
            btnAddCustomer.Click += BtnAddCustomer_Click;
            btnSave.Click += BtnSave_Click;
            btnPrint.Click += BtnPrint_Click;
            // Removed duplicate btnCancel.Click += BtnCancel_Click;
            dgvSaleItems.KeyDown += DgvSaleItems_KeyDown;
            nudDiscount.ValueChanged += (s, e) => CalculateTotals();
            
            // Initialize print document
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }
        
        private void CreatePaymentControls(Panel parent)
        {
            // Arrange controls horizontally with proper spacing
            const int LABEL_WIDTH = 120;
            const int CONTROL_HEIGHT = 30;
            const int START_X = 20;
            const int START_Y = 20;
            int currentY = ScaleVertical(START_Y);
            int spacing = ScaleVertical(15);
            
            // Totals section title
            var lblTotalsTitle = new MaterialLabel { 
                Text = "ملخص الفاتورة", 
                Location = new Point(ScaleHorizontal(START_X), currentY), 
                Size = ScaleSize(200, 25), 
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), 
                ForeColor = Color.FromArgb(52, 73, 94), 
                TextAlign = ContentAlignment.MiddleLeft 
            };
            currentY += ScaleVertical(35);
            
            // Subtotal row
            var lblSubtotalTitle = new MaterialLabel { Text = "المجموع الفرعي:", Location = new Point(ScaleHorizontal(START_X), currentY), Size = ScaleSize(LABEL_WIDTH, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            lblSubtotal = new MaterialLabel { Text = "0 د.ع", Location = new Point(ScaleHorizontal(START_X + LABEL_WIDTH + 10), currentY), Size = ScaleSize(150, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(46, 204, 113), TextAlign = ContentAlignment.MiddleLeft };
            currentY += spacing;
            
            // Discount row
            var lblDiscountTitle = new MaterialLabel { Text = "الخصم:", Location = new Point(ScaleHorizontal(START_X), currentY), Size = ScaleSize(LABEL_WIDTH, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            nudDiscount = new NumericUpDown { Location = new Point(ScaleHorizontal(START_X + LABEL_WIDTH + 10), currentY), Size = ScaleSize(150, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), Minimum = 0, Maximum = 999999, DecimalPlaces = 0 };
            currentY += spacing;
            
            // Total row
            var lblTotalTitle = new MaterialLabel { Text = "المجموع الكلي:", Location = new Point(ScaleHorizontal(START_X), currentY), Size = ScaleSize(LABEL_WIDTH, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            lblTotal = new MaterialLabel { Text = "0 د.ع", Location = new Point(ScaleHorizontal(START_X + LABEL_WIDTH + 10), currentY), Size = ScaleSize(150, CONTROL_HEIGHT), Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(231, 76, 60), TextAlign = ContentAlignment.MiddleLeft };
            currentY += spacing;
            
            // Payment method row
            var lblPaymentMethod = new MaterialLabel { Text = "طريقة الدفع:", Location = new Point(ScaleHorizontal(START_X), currentY), Size = ScaleSize(LABEL_WIDTH, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            cmbPaymentMethod = new MaterialComboBox { Location = new Point(ScaleHorizontal(START_X + LABEL_WIDTH + 10), currentY), Size = ScaleSize(150, CONTROL_HEIGHT), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cmbPaymentMethod.Items.AddRange(new object[] { "نقدي", "بطاقة", "تحويل" });
            cmbPaymentMethod.SelectedIndex = 0;
            currentY += spacing;
            
            // Notes row
            var lblNotes = new MaterialLabel { Text = "ملاحظات:", Location = new Point(ScaleHorizontal(START_X), currentY), Size = ScaleSize(LABEL_WIDTH, CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            txtNotes = new TextBox { Location = new Point(ScaleHorizontal(START_X + LABEL_WIDTH + 10), currentY), Size = ScaleSize(250, 80), Font = new Font("Segoe UI", 10F), Multiline = true, ScrollBars = ScrollBars.Vertical };
            
            parent.Controls.AddRange(new Control[] { 
                lblTotalsTitle, lblSubtotalTitle, lblSubtotal, lblDiscountTitle, nudDiscount, 
                lblTotalTitle, lblTotal, lblPaymentMethod, cmbPaymentMethod, lblNotes, txtNotes 
            });
        }
        
        private void LayoutControls()
        {
            // Layout handled in CreateControls for better RTL support
        }
        
        private async void SalesForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Ensure default data exists
                await _dataService.EnsureDefaultDataAsync();
                
                await LoadData();
                CalculateTotals();
            }
            catch (Exception ex)
        {
                MessageBox.Show($"خطأ في تحميل بيانات المبيعات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private async Task LoadData()
        {
            _products = await _dataService.GetAllProductsAsync();
            _customers = await _dataService.GetAllCustomersAsync();
            
            // Load customers with better organization
            cmbCustomer.Items.Clear();
            cmbCustomer.Items.Add(new { Text = "💵 عميل نقدي - بدون اسم", Value = 1 });
            
            // Add separator item (visual only)
            cmbCustomer.Items.Add(new { Text = "--- عملاء مسجلين ---", Value = -1 });
            
            int customerNumber = 1;
            foreach (var customer in _customers.Where(c => c.CustomerId > 1).OrderBy(c => c.Name))
            {
                cmbCustomer.Items.Add(new { Text = $"👤 {customerNumber}. {customer.Name} - هاتف: {customer.Phone ?? "غير محدد"}", Value = customer.CustomerId });
                customerNumber++;
            }
            
            cmbCustomer.DisplayMember = "Text";
            cmbCustomer.ValueMember = "Value";
            cmbCustomer.SelectedIndex = 0;
            
            // Add event to prevent selection of separator
            cmbCustomer.SelectedIndexChanged += CmbCustomer_SelectedIndexChanged;
            
            // Load categories
            await LoadCategories();
            
            // Load all products initially
            LoadProducts();
        }
        
        private async Task LoadCategories()
        {
            var categories = await _dataService.GetAllCategoriesAsync();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new { Text = "جميع الفئات", Value = 0 });
            foreach (var category in categories)
            {
                cmbCategory.Items.Add(new { Text = category.Name, Value = category.CategoryId });
            }
            cmbCategory.DisplayMember = "Text";
            cmbCategory.ValueMember = "Value";
            cmbCategory.SelectedIndex = 0;
        }
        
        private void LoadProducts(string searchTerm = "", int categoryId = 0)
        {
            var filteredProducts = _products.Where(p => p.IsActive && p.StockQuantity > 0);
            
            if (categoryId > 0)
                filteredProducts = filteredProducts.Where(p => p.CategoryId == categoryId);
                
            if (!string.IsNullOrEmpty(searchTerm))
                filteredProducts = filteredProducts.Where(p => 
                    p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (p.NameArabic?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
            
            cmbProduct.Items.Clear();
            cmbProduct.Items.Add(new { Text = "-- اختر المنتج --", Value = 0, StockQuantity = 0 });
            
            foreach (var product in filteredProducts.OrderBy(p => p.Name))
            {
                var displayText = $"{product.Name} - {product.StockQuantity} متوفر - {product.SellingPrice:N0} د.ع";
                cmbProduct.Items.Add(new { Text = displayText, Value = product.ProductId, StockQuantity = product.StockQuantity });
            }
            
            cmbProduct.DisplayMember = "Text";
            cmbProduct.ValueMember = "Value";
            cmbProduct.SelectedIndex = 0;
        }
        
        private void TxtProductSearch_TextChanged(object sender, EventArgs e)
        {
            var categoryId = cmbCategory.SelectedValue != null ? (int)((dynamic)cmbCategory.SelectedItem).Value : 0;
            LoadProducts(txtProductSearch.Text.Trim(), categoryId);
        }
        
        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem != null)
            {
                var categoryId = (int)((dynamic)cmbCategory.SelectedItem).Value;
                LoadProducts(txtProductSearch.Text.Trim(), categoryId);
            }
        }
        
        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem != null)
            {
                var selectedItem = (dynamic)cmbProduct.SelectedItem;
                var maxStock = (int)selectedItem.StockQuantity;
                
                if (maxStock > 0)
                {
                    nudQuantity.Maximum = maxStock;
                    nudQuantity.Value = Math.Min(nudQuantity.Value, maxStock);
                }
                else
                {
                    nudQuantity.Maximum = 1;
                    nudQuantity.Value = 1;
                }
            }
        }
        
        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            // Check if a product is properly selected
            if (cmbProduct.SelectedItem == null || cmbProduct.SelectedIndex <= 0)
            {
                MessageBox.Show("يرجى اختيار المنتج أولاً", "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }
            
            // Extract product ID from selected item
            var selectedItem = (dynamic)cmbProduct.SelectedItem;
            var productId = (int)selectedItem.Value;
            
            if (productId <= 0)
            {
                MessageBox.Show("يرجى اختيار منتج صحيح", "تحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }
            var quantity = (int)nudQuantity.Value;
            var product = _products.FirstOrDefault(p => p.ProductId == productId);
            
            if (product == null)
            {
                MessageBox.Show("المنتج المحدد غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (quantity > product.StockQuantity)
            {
                MessageBox.Show($"الكمية المطلوبة ({quantity}) أكبر من المتوفر في المخزون ({product.StockQuantity})", "كمية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }
            
            AddProductToSale(product, quantity);
        }
        
        private void AddProductToSale(Product product, int quantity)
        {
            var existing = _saleItems.FirstOrDefault(si => si.ProductId == product.ProductId);
            if (existing != null)
            {
                var newQuantity = existing.Quantity + quantity;
                if (newQuantity > product.StockQuantity)
                {
                    MessageBox.Show($"لا يمكن إضافة هذه الكمية. المتوفر: {product.StockQuantity}, الكمية الحالية في الفاتورة: {existing.Quantity}", "كمية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                existing.Quantity = newQuantity;
                existing.TotalAmount = existing.Quantity * existing.UnitPrice;
            }
            else
            {
                _saleItems.Add(new SaleItem
                {
                    ProductId = product.ProductId,
                    Product = product,
                    Quantity = quantity,
                    UnitPrice = product.SellingPrice,
                    TotalAmount = quantity * product.SellingPrice
                });
            }
            
            // Debug: Check items count after adding
            System.Diagnostics.Debug.WriteLine($"Items in sale after adding: {_saleItems.Count}");
            
            RefreshGrid();
            CalculateTotals();
            
            // Reset selection
            cmbProduct.SelectedIndex = 0;
            nudQuantity.Value = 1;
            txtProductSearch.Clear();
            
            // Show confirmation message
            MessageBox.Show($"تم إضافة {product.Name} للفاتورة بنجاح", "تم الإضافة", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
        }
        
        private void SetupGrid()
        {
            dgvSaleItems.AutoGenerateColumns = false;
            dgvSaleItems.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "المنتج", Width = 200 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "الكمية", Width = 80 },
                new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "سعر الوحدة (د.ع)", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TotalAmount", HeaderText = "الإجمالي (د.ع)", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } }
            });
        }
        
        private void RefreshGrid()
        {
            dgvSaleItems.DataSource = _saleItems.Select(si => new
            {
                ProductName = si.Product?.Name ?? "غير محدد",
                si.Quantity,
                si.UnitPrice,
                si.TotalAmount,
                ProductId = si.ProductId
            }).ToList();
            
            // Update the sales items title to show current status
            if (_lblSaleItemsTitle != null)
            {
                if (_saleItems?.Count > 0)
                {
                    _lblSaleItemsTitle.Text = $"عناصر الفاتورة ({_saleItems.Count} منتج) - جاهز للحفظ!";
                    _lblSaleItemsTitle.ForeColor = Color.FromArgb(39, 174, 96);
                }
                else
                {
                    _lblSaleItemsTitle.Text = "عناصر الفاتورة (لا توجد منتجات - اضغط 'إضافة المنتج')";
                    _lblSaleItemsTitle.ForeColor = Color.FromArgb(231, 76, 60);
                }
            }
        }
        
        private void DgvSaleItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvSaleItems.CurrentRow != null)
            {
                var data = dgvSaleItems.CurrentRow.DataBoundItem;
                var productId = (int)data.GetType().GetProperty("ProductId")?.GetValue(data)!;
                var item = _saleItems.FirstOrDefault(si => si.ProductId == productId);
                if (item != null)
                {
                    _saleItems.Remove(item);
                    RefreshGrid();
                    CalculateTotals();
                }
            }
        }
        
        private void CalculateTotals()
        {
            var subtotal = _saleItems.Sum(si => si.TotalAmount);
            var discount = nudDiscount.Value;
            var total = subtotal - discount;
            
            lblSubtotal.Text = $"{subtotal:N0} د.ع";
            lblTotal.Text = $"{total:N0} د.ع";
        }
        
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            // Debug: Check if items exist
            System.Diagnostics.Debug.WriteLine($"Sale items count: {_saleItems?.Count ?? 0}");
            if (_saleItems?.Any() == true)
            {
                System.Diagnostics.Debug.WriteLine($"Sale items: {string.Join(", ", _saleItems.Select(s => $"{s.Product?.Name} x{s.Quantity}"))}");
            }
            
            if (_saleItems == null || _saleItems.Count == 0)
            {
                var message = $"لا توجد منتجات في الفاتورة.\n\n" +
                             $"عدد المنتجات: {_saleItems?.Count ?? 0}\n" +
                             $"لإضافة منتج:\n" +
                             $"1. اختر المنتج من القائمة المنسدلة\n" +
                             $"2. حدد الكمية المطلوبة\n" +
                             $"3. اضغط زر 'إضافة المنتج' الأخضر";
                MessageBox.Show(message, "فاتورة فارغة", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }
            
            // Validate customer selection - more lenient check
            if (cmbCustomer.SelectedItem == null || cmbCustomer.SelectedIndex < 0)
            {
                // Auto-select first customer (cash customer) if none selected
                if (cmbCustomer.Items.Count > 0)
                {
                    cmbCustomer.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("يرجى اختيار العميل أو إضافة عميل جديد أولاً", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    cmbCustomer.Focus();
                    return;
                }
            }
            
            // Validate payment method - auto-select if not set
            if (cmbPaymentMethod.SelectedIndex < 0)
            {
                cmbPaymentMethod.SelectedIndex = 0; // Default to cash
            }
            
            try
            {
                btnSave.Enabled = false;
                btnSave.Text = "جاري الحفظ...";
                
                System.Diagnostics.Debug.WriteLine("=== Starting Sale Save Process ===");
                
                var customerId = ((dynamic)cmbCustomer.SelectedItem)?.Value ?? 1;
                var subtotal = _saleItems.Sum(si => si.TotalAmount);
                var discount = nudDiscount.Value;
                var total = subtotal - discount;
                
                System.Diagnostics.Debug.WriteLine($"Customer ID: {customerId}");
                System.Diagnostics.Debug.WriteLine($"Subtotal: {subtotal}, Discount: {discount}, Total: {total}");
                
                // Validate total amount
                if (total <= 0)
                {
                    MessageBox.Show("إجمالي الفاتورة يجب أن يكون أكبر من الصفر", "قيمة غير صحيحة", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                
                // Get customer object for the sale
                Customer? customer = null;
                if (customerId > 1) // Not cash customer
                {
                    customer = _customers.FirstOrDefault(c => c.CustomerId == customerId);
                }
                
                var sale = new Sale
                {
                    CustomerId = customerId,
                    Customer = customer, // Set customer object for printing
                    SaleDate = DateTime.Now, // Set to current date and time as requested
                    SubTotal = subtotal,
                    DiscountAmount = discount,
                    TotalAmount = total,
                    PaidAmount = total,
                    RemainingAmount = 0,
                    Status = SaleStatus.Completed,
                    PaymentMethod = (PaymentMethod)cmbPaymentMethod.SelectedIndex,
                    Notes = txtNotes?.Text?.Trim() ?? string.Empty,
                    CreatedDate = DateTime.Now,
                    LastModified = DateTime.Now
                };
                
                // Clone sale items to ensure they're properly initialized
                var saleItemsCopy = _saleItems.Select(si => new SaleItem
                {
                    ProductId = si.ProductId,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice,
                    DiscountAmount = 0,
                    TotalAmount = si.TotalAmount,
                    Product = si.Product
                }).ToList();
                
                sale.SaleItems = saleItemsCopy;
                
                System.Diagnostics.Debug.WriteLine($"Calling AddSaleAsync with {saleItemsCopy.Count} items");
                
                var success = await _dataService.AddSaleAsync(sale);
                
                System.Diagnostics.Debug.WriteLine($"AddSaleAsync returned: {success}");
                if (success)
                {
                    _lastSavedSale = sale; // Store for printing
                    btnPrint.Enabled = true; // Enable print button
                    btnDelete.Enabled = true; // Enable delete button
                    
                    // Update sale ID display
                    lblSaleId.Text = sale.SaleNumber;
                    lblSaleId.ForeColor = Color.FromArgb(39, 174, 96);
                    
                    MessageBox.Show($"تم حفظ الفاتورة بنجاح ✅\n\nرقم البيع: {sale.SaleNumber}\nرقم الفاتورة: {sale.InvoiceNumber}\nتم تحديث المخزون تلقائياً\n\nيمكنك الآن طباعة الفاتورة من زر الطباعة", "نجحت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    
                    ClearSale();
                    await LoadData(); // Refresh data to show updated stock
                }
                else
                {
                    MessageBox.Show("فشل في حفظ الفاتورة\n\nالأسباب المحتملة:\n• نفاد المخزون\n• خطأ في قاعدة البيانات\n• عدم توفر أذونات الكتابة\n\nالرجاء المحاولة مرة أخرى أو إعادة تشغيل التطبيق", "خطأ في الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("المخزون غير كافي") || ex.Message.Contains("Insufficient stock"))
            {
                MessageBox.Show(ex.Message, "كمية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("خطأ في مرجع قاعدة البيانات") || ex.Message.Contains("FOREIGN KEY constraint failed"))
            {
                MessageBox.Show(ex.Message, "خطأ في قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("حدث خطأ أثناء حفظ الفاتورة"))
            {
                // This is our custom database error message in Arabic
                MessageBox.Show(ex.Message, "خطأ في قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            catch (Exception ex)
            {
                // Generic error handling with debugging info
                var errorMessage = $"حدث خطأ غير متوقع أثناء حفظ الفاتورة:\n\n";
                errorMessage += $"تفاصيل الخطأ: {ex.Message}\n\n";
                errorMessage += "الحلول المقترحة:\n";
                errorMessage += "• أعد تشغيل التطبيق\n";
                errorMessage += "• تأكد من توفر مساحة كافية على القرص\n";
                errorMessage += "• تشغيل التطبيق بصلاحيات مدير النظام\n";
                errorMessage += "• التحقق من عدم وجود برامج مكافحة الفيروسات تحجب الملفات";
                
                MessageBox.Show(errorMessage, "خطأ في النظام", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                
                // Log detailed error for debugging
                System.Diagnostics.Debug.WriteLine($"Unexpected sale save error: {ex}");
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "💾 حفظ الفاتورة";
            }
        }
        
        private void ClearSale()
        {
            _saleItems.Clear();
            nudDiscount.Value = 0;
            txtNotes?.Clear();
            txtProductSearch?.Clear();
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
            nudQuantity.Value = 1;
            // Don't clear _lastSavedSale to keep print functionality available
            // _lastSavedSale = null; // Removed this line
            // Don't disable print button if we have a saved sale
            // btnPrint.Enabled = false; // Removed this line
            RefreshGrid();
            CalculateTotals();
        }
        
        private void StartNewSaleSession()
        {
            // Clear everything including print data for completely new session
            _saleItems.Clear();
            nudDiscount.Value = 0;
            txtNotes?.Clear();
            txtProductSearch?.Clear();
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
            nudQuantity.Value = 1;
            _lastSavedSale = null;
            btnPrint.Enabled = false;
            btnDelete.Enabled = false;
            lblSaleId.Text = "جديد";
            lblSaleId.ForeColor = Color.FromArgb(52, 152, 219);
            RefreshGrid();
            CalculateTotals();
        }
        
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (_lastSavedSale != null)
            {
                PrintInvoice();
            }
            else
            {
                MessageBox.Show("لا توجد فاتورة محفوظة للطباعة\nيرجى حفظ الفاتورة أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_lastSavedSale == null)
            {
                MessageBox.Show("لا توجد فاتورة محفوظة للحذف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }

            var result = MessageBox.Show(
                $"هل أنت متأكد من حذف البيع رقم {_lastSavedSale.SaleNumber}؟\n\n" +
                $"هذا الإجراء سيقوم بـ:\n" +
                $"• حذف البيع نهائياً\n" +
                $"• إرجاع الكميات للمخزون\n" +
                $"• لا يمكن التراجع عن هذا الإجراء\n\n" +
                $"هل تريد المتابعة؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RightAlign);

            if (result == DialogResult.Yes)
            {
                try
                {
                    btnDelete.Enabled = false;
                    btnDelete.Text = "جاري الحذف...";

                    var success = await _dataService.DeleteSaleAsync(_lastSavedSale.SaleId);
                    
                    if (success)
                    {
                        MessageBox.Show($"تم حذف البيع رقم {_lastSavedSale.SaleNumber} بنجاح\nتم إرجاع الكميات للمخزون", "تم الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        
                        // Reset UI
                        _lastSavedSale = null;
                        btnPrint.Enabled = false;
                        btnDelete.Enabled = false;
                        lblSaleId.Text = "جديد";
                        lblSaleId.ForeColor = Color.FromArgb(52, 152, 219);
                        
                        // Refresh data
                        await LoadData();
                    }
                    else
                    {
                        MessageBox.Show("فشل في حذف البيع\nيرجى المحاولة مرة أخرى", "خطأ في الحذف", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء حذف البيع:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                finally
                {
                    btnDelete.Enabled = true;
                    btnDelete.Text = "🗑️ حذف البيع";
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("هل أنت متأكد من إلغاء البيع الحالي؟\\nسيتم فقدان جميع البيانات غير المحفوظة", "تأكيد الإلغاء", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);
            
            if (result == DialogResult.Yes)
            {
                ClearSale();
            }
        }
                                        
        private void PrintInvoice()
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;
                
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_lastSavedSale == null) return;
            
            try
            {
                var graphics = e.Graphics;
                var font = new Font("Arial", 12);
                var titleFont = new Font("Arial", 16, FontStyle.Bold);
                var headerFont = new Font("Arial", 14, FontStyle.Bold);
                var smallFont = new Font("Arial", 10);
                
                var brush = Brushes.Black;
                float yPos = 50;
                float leftMargin = 50;
                float rightMargin = e.PageBounds.Width - 50;
                
                // Header - Store Name
                var storeTitle = "محاسب المتجر - فاتورة مبيعات";
                var titleSize = graphics.MeasureString(storeTitle, titleFont);
                graphics.DrawString(storeTitle, titleFont, brush, (e.PageBounds.Width - titleSize.Width) / 2, yPos);
                yPos += 40;
                
                // Invoice details
                graphics.DrawString($"رقم الفاتورة: {_lastSavedSale.InvoiceNumber ?? "N/A"}", font, brush, leftMargin, yPos);
                // Use the actual SaleDate instead of CreatedDate
                graphics.DrawString($"التاريخ: {_lastSavedSale.SaleDate:dd/MM/yyyy HH:mm}", font, brush, rightMargin - 200, yPos);
                yPos += 25;
                
                // Customer info - Load customer if _customers is empty
                var customer = _customers?.FirstOrDefault(c => c.CustomerId == _lastSavedSale.CustomerId);
                // Avoid blocking async call in print method, use customer name from saved sale if available
                var customerName = "عميل نقدي"; // Default name
                if (customer != null)
                {
                    customerName = customer.Name;
                }
                else if (_lastSavedSale.CustomerId.HasValue && _lastSavedSale.CustomerId.Value > 1)
                {
                    // Use customer name from saved sale if available
                    customerName = _lastSavedSale.Customer?.Name ?? "عميل مسجل";
                }
                graphics.DrawString($"العميل: {customerName}", font, brush, leftMargin, yPos);
                yPos += 35;
                
                // Table headers
                graphics.DrawString("المنتج", headerFont, brush, leftMargin, yPos);
                graphics.DrawString("الكمية", headerFont, brush, leftMargin + 200, yPos);
                graphics.DrawString("السعر", headerFont, brush, leftMargin + 300, yPos);
                graphics.DrawString("الإجمالي", headerFont, brush, leftMargin + 400, yPos);
                yPos += 30;
                
                // Draw line
                graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 10;
                
                // Items
                foreach (var item in _lastSavedSale.SaleItems ?? new List<SaleItem>())
                {
                    var productName = item.Product?.Name ?? item.Product?.NameArabic ?? "منتج غير معروف";
                    graphics.DrawString(productName, font, brush, leftMargin, yPos);
                    graphics.DrawString(item.Quantity.ToString(), font, brush, leftMargin + 200, yPos);
                    graphics.DrawString($"{item.UnitPrice:N0} د.ع", font, brush, leftMargin + 300, yPos);
                    graphics.DrawString($"{item.TotalAmount:N0} د.ع", font, brush, leftMargin + 400, yPos);
                    yPos += 25;
                }
                
                yPos += 20;
                graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 15;
                
                // Totals
                graphics.DrawString($"المجموع الفرعي: {_lastSavedSale.SubTotal:N0} د.ع", font, brush, leftMargin + 300, yPos);
                yPos += 25;
                
                if (_lastSavedSale.DiscountAmount > 0)
                {
                    graphics.DrawString($"الخصم: {_lastSavedSale.DiscountAmount:N0} د.ع", font, brush, leftMargin + 300, yPos);
                    yPos += 25;
                }
                
                graphics.DrawString($"الإجمالي النهائي: {_lastSavedSale.TotalAmount:N0} د.ع", headerFont, brush, leftMargin + 300, yPos);
                yPos += 30;
                
                // Payment method
                var paymentMethods = new[] { "نقدي", "بطاقة ائتمان", "حوالة بنكية", "آجل" };
                var paymentMethod = (int)_lastSavedSale.PaymentMethod < paymentMethods.Length ? paymentMethods[(int)_lastSavedSale.PaymentMethod] : "غير محدد";
                graphics.DrawString($"طريقة الدفع: {paymentMethod}", font, brush, leftMargin, yPos);
                
                // Notes
                if (!string.IsNullOrEmpty(_lastSavedSale.Notes))
                {
                    yPos += 25;
                    graphics.DrawString($"ملاحظات: {_lastSavedSale.Notes}", smallFont, brush, leftMargin, yPos);
                }
                
                // Footer
                yPos = e.PageBounds.Height - 100;
                graphics.DrawString("شكراً لزيارتكم", font, brush, (e.PageBounds.Width - graphics.MeasureString("شكراً لزيارتكم", font).Width) / 2, yPos);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إعداد الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void CmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Prevent selection of separator item
            if (cmbCustomer.SelectedItem != null)
            {
                var selectedValue = ((dynamic)cmbCustomer.SelectedItem).Value;
                if (selectedValue == -1) // Separator item
                {
                    cmbCustomer.SelectedIndex = 0; // Reset to cash customer
                }
            }
        }

        private async void BtnAddCustomer_Click(object sender, EventArgs e)
        {
            // Create a simple form to add a new customer
            var customerForm = new Form
            {
                Text = "إضافة عميل جديد",
                Size = ScaleSize(400, 350), // Increased height to accommodate all controls
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblName = new Label { Text = "اسم العميل:", Location = ScalePoint(20, 30), Size = ScaleSize(100, 25), Font = new Font("Segoe UI", 10F) };
            var txtName = new TextBox { Location = ScalePoint(130, 30), Size = ScaleSize(200, 25), Font = new Font("Segoe UI", 10F) };

            var lblPhone = new Label { Text = "رقم الهاتف:", Location = ScalePoint(20, 70), Size = ScaleSize(100, 25), Font = new Font("Segoe UI", 10F) };
            var txtPhone = new TextBox { Location = ScalePoint(130, 70), Size = ScaleSize(200, 25), Font = new Font("Segoe UI", 10F) };

            var lblEmail = new Label { Text = "البريد الإلكتروني:", Location = ScalePoint(20, 110), Size = ScaleSize(100, 25), Font = new Font("Segoe UI", 10F) };
            var txtEmail = new TextBox { Location = ScalePoint(130, 110), Size = ScaleSize(200, 25), Font = new Font("Segoe UI", 10F) };

            var lblAddress = new Label { Text = "العنوان:", Location = ScalePoint(20, 150), Size = ScaleSize(100, 25), Font = new Font("Segoe UI", 10F) };
            var txtAddress = new TextBox { Location = ScalePoint(130, 150), Size = ScaleSize(200, 25), Font = new Font("Segoe UI", 10F) };

            var btnSaveCustomer = new Button 
            { 
                Text = "حفظ", 
                Location = ScalePoint(200, 200), 
                Size = ScaleSize(75, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            var btnCancelCustomer = new Button 
            { 
                Text = "إلغاء", 
                Location = ScalePoint(110, 200), 
                Size = ScaleSize(75, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };

            btnSaveCustomer.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("يرجى إدخال اسم العميل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    txtName.Focus();
                    return;
                }

                var newCustomer = new Customer
                {
                    Name = txtName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    CreatedDate = DateTime.Now
                };

                try
                {
                    var success = await _dataService.AddCustomerAsync(newCustomer);
                    if (success)
                    {
                        MessageBox.Show("تم إضافة العميل بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        customerForm.DialogResult = DialogResult.OK;
                        customerForm.Close();
                        
                        // Reload customers and select the newly added customer
                        await LoadData();
                        // Find and select the newly added customer
                        for (int i = 0; i < cmbCustomer.Items.Count; i++)
                        {
                            var item = cmbCustomer.Items[i];
                            if (item.GetType().GetProperty("Value") != null)
                            {
                                var value = (int)item.GetType().GetProperty("Value").GetValue(item);
                                if (value == newCustomer.CustomerId)
                                {
                                    cmbCustomer.SelectedIndex = i;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("فشل في إضافة العميل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            };

            btnCancelCustomer.Click += (s, ev) =>
            {
                customerForm.DialogResult = DialogResult.Cancel;
                customerForm.Close();
            };

            customerForm.Controls.AddRange(new Control[] { lblName, txtName, lblPhone, txtPhone, lblEmail, txtEmail, lblAddress, txtAddress, btnSaveCustomer, btnCancelCustomer });

            if (customerForm.ShowDialog() == DialogResult.OK)
            {
                // Customer was added successfully
            }
        }
    }
}