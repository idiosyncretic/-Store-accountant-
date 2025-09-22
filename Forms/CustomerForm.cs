using StoreAccountant.Services;
using StoreAccountant.Models;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class CustomerForm : BaseForm
    {
        private List<Customer> _customers = new List<Customer>();
        private Customer? _selectedCustomer;
        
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
        private DataGridView dgvCustomers;
        private GroupBox gbCustomerDetails;
        private TextBox txtName;
        // Removed txtNameArabic as per user request
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        public CustomerForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "إدارة العملاء";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            this.Load += CustomerForm_Load;
            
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
                PlaceholderText = "البحث في العملاء..."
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
                Text = "➕ إضافة عميل",
                Location = new Point(340, 25),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnEdit = new Button
            {
                Text = "✏️ تعديل",
                Location = new Point(470, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnDelete = new Button
            {
                Text = "🗑️ حذف",
                Location = new Point(580, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnRefresh = new Button
            {
                Text = "🔄 تحديث",
                Location = new Point(690, 25),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            // DataGridView
            dgvCustomers = new DataGridView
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
            
            // Customer details
            gbCustomerDetails = new GroupBox
            {
                Text = "تفاصيل العميل",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(10)
            };
            
            CreateCustomerDetailsControls();
        }
        
        private void CreateCustomerDetailsControls()
        {
            txtName = new TextBox { Location = new Point(50, 50), Size = new Size(250, 25) };
            txtPhone = new TextBox { Location = new Point(50, 90), Size = new Size(250, 25) };
            txtEmail = new TextBox { Location = new Point(50, 130), Size = new Size(250, 25) };
            txtAddress = new TextBox { Location = new Point(50, 170), Size = new Size(250, 60), Multiline = true };
            
            chkIsActive = new CheckBox
            {
                Text = "العميل نشط",
                Location = new Point(50, 245),
                Checked = true
            };
            
            btnSave = new Button
            {
                Text = "💾 حفظ",
                Location = new Point(50, 280),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            btnCancel = new Button
            {
                Text = "❌ إلغاء",
                Location = new Point(160, 280),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            
            // Add labels
            var lblName = new Label { Text = "اسم العميل *:", Location = new Point(320, 50), Size = new Size(100, 25), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            var lblPhone = new Label { Text = "رقم الهاتف:", Location = new Point(320, 90), Size = new Size(80, 25) };
            var lblEmail = new Label { Text = "البريد الإلكتروني:", Location = new Point(320, 130), Size = new Size(100, 25) };
            var lblAddress = new Label { Text = "العنوان:", Location = new Point(320, 170), Size = new Size(80, 25) };
            
            gbCustomerDetails.Controls.AddRange(new Control[] {
                lblName, txtName, lblPhone, txtPhone, lblEmail, txtEmail,
                lblAddress, txtAddress, chkIsActive, btnSave, btnCancel
            });
            
            SetEditMode(false);
        }
        
        private void LayoutControls()
        {
            panelTop.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit, btnDelete, btnRefresh });
            panelLeft.Controls.Add(dgvCustomers);
            panelRight.Controls.Add(gbCustomerDetails);
            
            this.Controls.Add(panelRight);
            this.Controls.Add(panelLeft);
            this.Controls.Add(panelTop);
            
            // Event handlers
            btnSearch.Click += async (s, e) => await SearchCustomers();
            btnRefresh.Click += async (s, e) => await LoadCustomers();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;
        }
        
        private async void CustomerForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadCustomers();
                SetupDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private async Task LoadCustomers()
        {
            _customers = await _dataService.GetAllCustomersAsync();
            RefreshGrid();
        }
        
        private void SetupDataGridView()
        {
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.Columns.Clear();
            
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "اسم العميل", Width = 150 },
                new DataGridViewTextBoxColumn { DataPropertyName = "NameArabic", HeaderText = "الاسم بالعربية", Width = 150 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Phone", HeaderText = "رقم الهاتف", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "البريد الإلكتروني", Width = 180 },
                new DataGridViewTextBoxColumn { DataPropertyName = "AccountBalance", HeaderText = "رصيد الحساب", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C" } },
                new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "نشط", Width = 50 }
            });
        }
        
        private void RefreshGrid()
        {
            dgvCustomers.DataSource = _customers.ToList();
        }
        
        private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem != null)
            {
                _selectedCustomer = (Customer)dgvCustomers.CurrentRow.DataBoundItem;
                LoadCustomerDetails();
            }
        }
        
        private void LoadCustomerDetails()
        {
            if (_selectedCustomer == null) return;
            
            txtName.Text = _selectedCustomer.Name;
            txtPhone.Text = _selectedCustomer.Phone;
            txtEmail.Text = _selectedCustomer.Email;
            txtAddress.Text = _selectedCustomer.Address;
            chkIsActive.Checked = _selectedCustomer.IsActive;
        }
        
        private void SetEditMode(bool editing)
        {
            txtName.Enabled = editing;
            txtPhone.Enabled = editing;
            txtEmail.Enabled = editing;
            txtAddress.Enabled = editing;
            chkIsActive.Enabled = editing;
            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;
        }
        
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            _selectedCustomer = null;
            ClearForm();
            SetEditMode(true);
            txtName.Focus();
        }
        
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer != null)
            {
                SetEditMode(true);
                txtName.Focus();
            }
        }
        
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null) return;
            
            var result = MessageBox.Show($"هل تريد حذف العميل '{_selectedCustomer.Name}'؟",
                "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    _selectedCustomer.IsActive = false;
                    var success = await _dataService.UpdateCustomerAsync(_selectedCustomer);
                    if (success)
                    {
                        MessageBox.Show("تم حذف العميل بنجاح", "نجح");
                        await LoadCustomers();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
                }
            }
        }
        
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            
            try
            {
                var customer = _selectedCustomer ?? new Customer();
                customer.Name = txtName.Text.Trim();
                customer.NameArabic = txtName.Text.Trim(); // Use same value for both
                customer.Phone = txtPhone.Text.Trim();
                customer.Email = txtEmail.Text.Trim();
                customer.Address = txtAddress.Text.Trim();
                customer.IsActive = chkIsActive.Checked;
                
                bool success;
                if (_selectedCustomer == null)
                {
                    success = await _dataService.AddCustomerAsync(customer);
                }
                else
                {
                    success = await _dataService.UpdateCustomerAsync(customer);
                }
                
                if (success)
                {
                    MessageBox.Show("تم حفظ العميل بنجاح", "نجح");
                    await LoadCustomers();
                    SetEditMode(false);
                }
                else
                {
                    MessageBox.Show("فشل في حفظ العميل", "خطأ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            }
        }
        
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            SetEditMode(false);
            LoadCustomerDetails();
        }
        
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم العميل", "تحقق من البيانات");
                return false;
            }
            
            return true;
        }
        
        private void ClearForm()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            chkIsActive.Checked = true;
        }
        
        private async Task SearchCustomers()
        {
            var searchTerm = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchTerm))
            {
                await LoadCustomers();
                return;
            }
            
            _customers = _customers.Where(c =>
                c.Name.ToLower().Contains(searchTerm) ||
                c.NameArabic.ToLower().Contains(searchTerm) ||
                c.Phone.ToLower().Contains(searchTerm) ||
                c.Email.ToLower().Contains(searchTerm)
            ).ToList();
            
            RefreshGrid();
        }
    }
}