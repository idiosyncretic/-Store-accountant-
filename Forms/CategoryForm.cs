using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class CategoryForm : BaseForm
    {
        private List<Category> _categories = new List<Category>();
        private Category? _selectedCategory;
        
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
        private DataGridView dgvCategories;
        private GroupBox gbCategoryDetails;
        private TextBox txtName;
        // Removed txtNameArabic as per user request
        private TextBox txtDescription;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        public CategoryForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "إدارة الفئات";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1000, 700);
            this.WindowState = FormWindowState.Maximized;
            this.Load += CategoryForm_Load;
            
            CreateControls();
            LayoutControls();
        }
        
        private void CreateControls()
        {
            // Main panels
            panelTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            panelLeft = new Panel { Dock = DockStyle.Left, Width = 600 };
            panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            
            // Search and action controls
            txtSearch = new TextBox
            {
                Location = new Point(20, 25),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "البحث في الفئات..."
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
                Text = "➕ إضافة فئة",
                Location = new Point(350, 25),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnEdit = new Button
            {
                Text = "✏️ تعديل",
                Location = new Point(480, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnDelete = new Button
            {
                Text = "🗑️ حذف",
                Location = new Point(590, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnRefresh = new Button
            {
                Text = "🔄 تحديث",
                Location = new Point(700, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            // DataGridView
            dgvCategories = new DataGridView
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
            
            // Category details
            gbCategoryDetails = new GroupBox
            {
                Text = "تفاصيل الفئة",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(10)
            };
            
            CreateCategoryDetailsControls();
        }
        
        private void CreateCategoryDetailsControls()
        {
            txtName = new TextBox 
            { 
                Location = new Point(50, 50), 
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            txtDescription = new TextBox 
            { 
                Location = new Point(50, 85), 
                Size = new Size(250, 60),
                Multiline = true,
                Font = new Font("Segoe UI", 10F)
            };
            
            chkIsActive = new CheckBox
            {
                Text = "الفئة نشطة",
                Location = new Point(50, 155),
                Checked = true,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnSave = new Button
            {
                Text = "💾 حفظ",
                Location = new Point(50, 195),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnCancel = new Button
            {
                Text = "❌ إلغاء",
                Location = new Point(160, 195),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            // Add labels
            var lblName = new Label 
            { 
                Text = "اسم الفئة:", 
                Location = new Point(320, 50), 
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            var lblNameArabic = new Label 
            { 
                Text = "الاسم بالعربية:", 
                Location = new Point(320, 85), 
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            var lblDescription = new Label 
            { 
                Text = "الوصف:", 
                Location = new Point(320, 120), 
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 10F)
            };
            
            gbCategoryDetails.Controls.AddRange(new Control[] {
                lblName, txtName, lblDescription, txtDescription, 
                chkIsActive, btnSave, btnCancel
            });
            
            SetEditMode(false);
        }
        
        private void LayoutControls()
        {
            panelTop.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit, btnDelete, btnRefresh });
            panelLeft.Controls.Add(dgvCategories);
            panelRight.Controls.Add(gbCategoryDetails);
            
            this.Controls.Add(panelRight);
            this.Controls.Add(panelLeft);
            this.Controls.Add(panelTop);
            
            // Event handlers
            btnSearch.Click += async (s, e) => await SearchCategories();
            btnRefresh.Click += async (s, e) => await LoadCategories();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
        }
        
        private async void CategoryForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadCategories();
                SetupDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private async Task LoadCategories()
        {
            _categories = await _dataService.GetAllCategoriesAsync();
            RefreshGrid();
        }
        
        private void SetupDataGridView()
        {
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.Columns.Clear();
            
            dgvCategories.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "اسم الفئة", Width = 200 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "الوصف", Width = 200 },
                new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "نشط", Width = 70 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CreatedDate", HeaderText = "تاريخ الإنشاء", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" } }
            });
        }
        
        private void RefreshGrid()
        {
            dgvCategories.DataSource = _categories.ToList();
        }
        
        private void DgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow?.DataBoundItem != null)
            {
                _selectedCategory = (Category)dgvCategories.CurrentRow.DataBoundItem;
                LoadCategoryDetails();
            }
        }
        
        private void LoadCategoryDetails()
        {
            if (_selectedCategory == null) return;
            
            txtName.Text = _selectedCategory.Name;
            txtDescription.Text = _selectedCategory.Description;
            chkIsActive.Checked = _selectedCategory.IsActive;
        }
        
        private void SetEditMode(bool editing)
        {
            txtName.Enabled = editing;
            txtDescription.Enabled = editing;
            chkIsActive.Enabled = editing;
            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;
        }
        
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            _selectedCategory = null;
            ClearForm();
            SetEditMode(true);
            txtName.Focus();
        }
        
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedCategory != null)
            {
                SetEditMode(true);
                txtName.Focus();
            }
            else
            {
                MessageBox.Show("يرجى اختيار فئة للتعديل", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCategory == null) 
            {
                MessageBox.Show("يرجى اختيار فئة للحذف", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }
            
            // Check if category has products
            var hasProducts = await _dataService.CategoryHasProductsAsync(_selectedCategory.CategoryId);
            if (hasProducts)
            {
                MessageBox.Show($"لا يمكن حذف الفئة '{_selectedCategory.Name}' لأنها مرتبطة بمنتجات موجودة.\n\nيجب أولاً:\n• بيع جميع المنتجات المرتبطة بهذه الفئة\n• أو حذف المنتجات المرتبطة بهذه الفئة\n• أو نقل المنتجات إلى فئة أخرى",
                    "لا يمكن حذف الفئة", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return;
            }
            
            var result = MessageBox.Show($"هل تريد حذف الفئة '{_selectedCategory.Name}'؟\nهذا الإجراء لا يمكن التراجع عنه.",
                "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);
            
            if (result == DialogResult.Yes)
            {
                var success = await _dataService.DeleteCategoryAsync(_selectedCategory.CategoryId);
                if (success)
                {
                    MessageBox.Show("تم حذف الفئة بنجاح", "نجح", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    await LoadCategories();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف الفئة. حاول مرة أخرى.", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }
        
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            
            try
            {
                var category = _selectedCategory ?? new Category();
                category.Name = txtName.Text.Trim();
                category.NameArabic = txtName.Text.Trim(); // Use same value for both
                category.Description = txtDescription.Text.Trim();
                category.IsActive = chkIsActive.Checked;
                
                bool success;
                if (_selectedCategory == null)
                {
                    success = await _dataService.AddCategoryAsync(category);
                }
                else
                {
                    success = await _dataService.UpdateCategoryAsync(category);
                }
                
                if (success)
                {
                    MessageBox.Show("تم حفظ الفئة بنجاح", "نجح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    await LoadCategories();
                    SetEditMode(false);
                }
                else
                {
                    MessageBox.Show("فشل في حفظ الفئة", "خطأ",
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
            LoadCategoryDetails();
        }
        
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الفئة", "تحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                txtName.Focus();
                return false;
            }
            
            return true;
        }
        
        private void ClearForm()
        {
            txtName.Clear();
            txtDescription.Clear();
            chkIsActive.Checked = true;
        }
        
        private async Task SearchCategories()
        {
            var searchTerm = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchTerm))
            {
                await LoadCategories();
                return;
            }
            
            var filteredCategories = _categories.Where(c =>
                c.Name.ToLower().Contains(searchTerm) ||
                (c.NameArabic?.ToLower().Contains(searchTerm) ?? false) ||
                c.Description.ToLower().Contains(searchTerm)
            ).ToList();
            
            dgvCategories.DataSource = filteredCategories;
        }
    }
}