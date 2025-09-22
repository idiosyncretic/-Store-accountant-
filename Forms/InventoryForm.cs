using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class InventoryForm : BaseForm
    {
        private List<Product> _products = new List<Product>();
        
        private DataGridView dgvInventory;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnAdjust;
        private Label lblLowStockAlert;

        public InventoryForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "إدارة المخزون";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += InventoryForm_Load;
            
            CreateControls();
            LayoutControls();
        }
        
        private void CreateControls()
        {
            // Top panel for search and actions
            var panelTop = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White, Padding = new Padding(10) };
            
            var lblTitle = new Label
            {
                Text = "إدارة المخزون",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(20, 10),
                Size = new Size(200, 30),
                ForeColor = Color.FromArgb(52, 152, 219)
            };
            
            txtSearch = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(200, 25),
                PlaceholderText = "البحث في المنتجات..."
            };
            
            btnSearch = new Button
            {
                Text = "🔍 بحث",
                Location = new Point(230, 50),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnRefresh = new Button
            {
                Text = "🔄 تحديث",
                Location = new Point(340, 50),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnAdjust = new Button
            {
                Text = "⚙️ تعديل المخزون",
                Location = new Point(450, 50),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            lblLowStockAlert = new Label
            {
                Text = "⚠️ تنبيه: لا توجد منتجات منخفضة المخزون",
                Location = new Point(620, 50),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 174, 96)
            };
            
            panelTop.Controls.AddRange(new Control[] { lblTitle, txtSearch, btnSearch, btnRefresh, btnAdjust, lblLowStockAlert });
            
            // Main inventory grid
            dgvInventory = new DataGridView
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
            
            SetupInventoryGrid();
            
            this.Controls.Add(dgvInventory);
            this.Controls.Add(panelTop);
        }
        
        private void SetupInventoryGrid()
        {
            dgvInventory.AutoGenerateColumns = false;
            dgvInventory.Columns.Clear();
            
            dgvInventory.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "اسم المنتج", Width = 250 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "الفئة", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "المخزون الحالي", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "MinStockLevel", HeaderText = "الحد الأدنى", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Unit", HeaderText = "الوحدة", Width = 80 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SellingPrice", HeaderText = "سعر البيع (د.ع)", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "StockValue", HeaderText = "قيمة المخزون (د.ع)", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "الحالة", Width = 100 }
            });
            
            // Apply conditional formatting for low stock
            dgvInventory.CellFormatting += DgvInventory_CellFormatting;
        }
        
        private void DgvInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInventory.Columns[e.ColumnIndex].DataPropertyName == "StockQuantity" && e.RowIndex >= 0)
            {
                var row = dgvInventory.Rows[e.RowIndex];
                
                // Safely get values with null checks
                var stockCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.OwningColumn.DataPropertyName == "StockQuantity");
                var minStockCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.OwningColumn.DataPropertyName == "MinStockLevel");
                
                if (stockCell?.Value != null && minStockCell?.Value != null)
                {
                    var stockQuantity = Convert.ToInt32(stockCell.Value);
                    var minStockLevel = Convert.ToInt32(minStockCell.Value);
                    
                    if (stockQuantity <= minStockLevel)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 240); // Light red
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(169, 68, 66);
                    }
                    else if (stockQuantity <= minStockLevel * 1.5)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220); // Light yellow
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(138, 109, 59);
                    }
                }
            }
        }
        
        private void LayoutControls()
        {
            // Event handlers
            btnSearch.Click += async (s, e) => await SearchProducts();
            btnRefresh.Click += async (s, e) => await LoadInventoryData();
            btnAdjust.Click += BtnAdjust_Click;
            txtSearch.KeyPress += async (s, e) => { if (e.KeyChar == (char)Keys.Enter) await SearchProducts(); };
        }
        
        private async void InventoryForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadInventoryData();
                await CheckLowStockAlerts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات المخزون: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private async Task LoadInventoryData()
        {
            try
            {
                _products = await _dataService.GetAllProductsAsync();
                RefreshInventoryGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات المخزون: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void RefreshInventoryGrid()
        {
            try
            {
                var inventoryData = _products.Select(p => new
                {
                    ProductId = p.ProductId,
                    Name = p.Name ?? "غير محدد",
                    CategoryName = p.Category?.NameArabic ?? p.Category?.Name ?? "غير محدد",
                    StockQuantity = p.StockQuantity,
                    MinStockLevel = p.MinStockLevel,
                    Unit = p.Unit ?? "قطعة",
                    SellingPrice = p.SellingPrice,
                    StockValue = p.StockQuantity * p.SellingPrice,
                    Status = GetStockStatus(p.StockQuantity, p.MinStockLevel)
                }).ToList();
                
                dgvInventory.DataSource = null;
                dgvInventory.DataSource = inventoryData;
                dgvInventory.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحديث بيانات المخزون: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private string GetStockStatus(int stockQuantity, int minStockLevel)
        {
            if (stockQuantity <= 0)
                return "نفد المخزون";
            else if (stockQuantity <= minStockLevel)
                return "مخزون منخفض";
            else if (stockQuantity <= minStockLevel * 1.5)
                return "تحت المراقبة";
            else
                return "متوفر";
        }
        
        private async Task CheckLowStockAlerts()
        {
            try
            {
                var lowStockProducts = await _dataService.GetLowStockProductsAsync();
                
                if (lowStockProducts.Any())
                {
                    lblLowStockAlert.Text = $"⚠️ تنبيه: {lowStockProducts.Count} منتج(ات) منخفض(ة) المخزون";
                    lblLowStockAlert.ForeColor = Color.FromArgb(231, 76, 60);
                }
                else
                {
                    lblLowStockAlert.Text = "✅ جميع المنتجات ضمن المستوى المطلوب";
                    lblLowStockAlert.ForeColor = Color.FromArgb(39, 174, 96);
                }
            }
            catch (Exception ex)
            {
                lblLowStockAlert.Text = $"خطأ في فحص التنبيهات: {ex.Message}";
                lblLowStockAlert.ForeColor = Color.FromArgb(231, 76, 60);
            }
        }
        
        private async Task SearchProducts()
        {
            var searchTerm = txtSearch.Text.Trim().ToLower();
            
            if (string.IsNullOrEmpty(searchTerm))
            {
                await LoadInventoryData();
                return;
            }
            
            var filteredProducts = _products.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                (p.NameArabic?.ToLower().Contains(searchTerm) ?? false) ||
                p.SKU.ToLower().Contains(searchTerm) ||
                (p.Category?.Name.ToLower().Contains(searchTerm) ?? false) ||
                (p.Category?.NameArabic?.ToLower().Contains(searchTerm) ?? false)
            ).ToList();
            
            _products = filteredProducts;
            RefreshInventoryGrid();
        }
        
        private void BtnAdjust_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow?.DataBoundItem != null)
            {
                var selectedData = dgvInventory.CurrentRow.DataBoundItem;
                var productId = (int)selectedData.GetType().GetProperty("ProductId")?.GetValue(selectedData)!;
                var product = _products.FirstOrDefault(p => p.ProductId == productId);
                
                if (product != null)
                {
                    ShowInventoryAdjustmentDialog(product);
                }
            }
            else
            {
                MessageBox.Show("يرجى اختيار منتج لتعديل مخزونه", "لم يتم اختيار منتج", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private async void ShowInventoryAdjustmentDialog(Product product)
        {
            var adjustmentForm = new Form
            {
                Text = $"تعديل مخزون {product.Name}",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.White
            };
            
            var lblProductName = new Label
            {
                Text = $"المنتج: {product.Name}",
                Location = new Point(20, 20),
                Size = new Size(350, 25),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            var lblCurrentStock = new Label
            {
                Text = $"المخزون الحالي: {product.StockQuantity} {product.Unit}",
                Location = new Point(20, 60),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            var lblNewStock = new Label
            {
                Text = "المخزون الجديد:",
                Location = new Point(20, 100),
                Size = new Size(100, 25)
            };
            
            var nudNewStock = new NumericUpDown
            {
                Location = new Point(130, 100),
                Size = new Size(100, 25),
                Maximum = 999999,
                Value = product.StockQuantity
            };
            
            var lblNotes = new Label
            {
                Text = "ملاحظات:",
                Location = new Point(20, 140),
                Size = new Size(60, 25)
            };
            
            var txtNotes = new TextBox
            {
                Location = new Point(20, 170),
                Size = new Size(340, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            
            var btnSave = new Button
            {
                Text = "حفظ",
                Location = new Point(200, 240),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            
            var btnCancel = new Button
            {
                Text = "إلغاء",
                Location = new Point(290, 240),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            
            adjustmentForm.Controls.AddRange(new Control[] {
                lblProductName, lblCurrentStock, lblNewStock, nudNewStock,
                lblNotes, txtNotes, btnSave, btnCancel
            });
            
            if (adjustmentForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var newQuantity = (int)nudNewStock.Value;
                    var notes = txtNotes.Text.Trim();
                    
                    if (string.IsNullOrEmpty(notes))
                    {
                        notes = $"تعديل يدوي من {product.StockQuantity} إلى {newQuantity}";
                    }
                    
                    var success = await _dataService.AdjustInventoryAsync(product.ProductId, newQuantity, notes);
                    
                    if (success)
                    {
                        MessageBox.Show("تم تعديل المخزون بنجاح", "نجحت العملية",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        await LoadInventoryData();
                        await CheckLowStockAlerts();
                    }
                    else
                    {
                        MessageBox.Show("فشل في تعديل المخزون", "خطأ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في تعديل المخزون: {ex.Message}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
            adjustmentForm.Dispose();
        }
    }
}