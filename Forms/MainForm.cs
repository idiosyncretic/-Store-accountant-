using StoreAccountant.Forms;
using StoreAccountant.Services;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using MaterialSkin;
using MaterialSkin.Controls;

namespace StoreAccountant.Forms
{
    public partial class MainForm : MaterialForm
    {
        public JsonDataService _dataService; // Made public for tab customization access
        private System.Windows.Forms.Timer _dateTimeTimer;
        private System.Windows.Forms.Timer _colorUpdateTimer;
        private Button? _activeButton;
        private Form? _currentChildForm;

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        public MainForm()
        {
            InitializeComponent();
            _dataService = new JsonDataService();
            
            // Initialize MaterialSkin theme
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700, Primary.Blue500,
                Accent.Blue400, TextShade.WHITE);
            
            // Initialize timer for date/time display
            _dateTimeTimer = new System.Windows.Forms.Timer();
            _dateTimeTimer.Interval = 500; // Update every half second for better accuracy
            _dateTimeTimer.Tick += DateTimeTimer_Tick;
            _dateTimeTimer.Start();
            
            // Initialize timer for color updates to override MaterialSkin
            _colorUpdateTimer = new System.Windows.Forms.Timer();
            _colorUpdateTimer.Interval = 100; // Update frequently to override MaterialSkin
            _colorUpdateTimer.Tick += ColorUpdateTimer_Tick;
            _colorUpdateTimer.Start();
            
            // Set initial date/time immediately
            UpdateDateTime();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Load dashboard by default
                OpenChildForm(new DashboardForm(_dataService));
                
                // Update date/time
                UpdateDateTime();
                
                // Set window icon and additional properties
                SetupFormAppearance();
                
                // Setup context menu for tab customization
                SetupTabCustomization();
                
                // Apply tab visibility and ordering settings
                ApplyTabConfiguration();
                
                // Ensure button colors are set correctly after MaterialSkin initialization
                await Task.Delay(100); // Small delay to ensure MaterialSkin has processed
                SetActiveButton(btnDashboard); // Set dashboard as active by default
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل التطبيق: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error, 
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void SetupFormAppearance()
        {
            // Set form properties for modern appearance
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            
            // Add shadow effect to form
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(240, 242, 247);
        }

        private void DateTimeTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void ColorUpdateTimer_Tick(object sender, EventArgs e)
        {
            // Force update button colors to override MaterialSkin
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(51, 51, 76); // Dark blue for active (not purple)
                _activeButton.ForeColor = Color.White;
                _activeButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
                _activeButton.FlatStyle = FlatStyle.Flat;
                _activeButton.FlatAppearance.BorderSize = 0;
                _activeButton.UseVisualStyleBackColor = false;
            }
        }
        
        private void Button_Paint(object sender, PaintEventArgs e)
        {
            // Custom paint handler to ensure button colors are always correct
            var button = sender as Button;
            if (button != null)
            {
                Color backColor;
                Color foreColor;
                
                // Determine colors based on whether this is the active button
                if (button == _activeButton)
                {
                    backColor = Color.FromArgb(51, 51, 76); // Dark blue for active (not purple)
                    foreColor = Color.White;
                }
                else
                {
                    backColor = Color.FromArgb(51, 51, 76); // Dark blue for inactive
                    foreColor = Color.White;
                }
                
                using (var brush = new SolidBrush(backColor))
                {
                    e.Graphics.FillRectangle(brush, button.ClientRectangle);
                }
                
                // Draw text with proper alignment
                var textFormat = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft;
                if (button.TextAlign == ContentAlignment.MiddleRight)
                {
                    textFormat = TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft;
                }
                else if (button.TextAlign == ContentAlignment.MiddleLeft)
                {
                    textFormat = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft;
                }
                
                TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle, 
                    foreColor, backColor, textFormat);
            }
        }

        private void UpdateDateTime()
        {
            try
            {
                var now = DateTime.Now;
                // Arabic-friendly date and time format with current accurate date and time
                var arabicDate = now.ToString("dd/MM/yyyy", new System.Globalization.CultureInfo("ar-IQ"));
                var time = now.ToString("HH:mm:ss");
                var dayName = now.ToString("dddd", new System.Globalization.CultureInfo("ar-IQ"));
                
                lblDateTime.Text = $"{dayName} - {arabicDate} - {time}";
                
                // Ensure the label is visible and properly refreshed
                lblDateTime.Invalidate();
                lblDateTime.Update();
                
                // Force refresh of the parent panel to ensure display update
                lblDateTime.Parent?.Invalidate();
            }
            catch (Exception ex)
            {
                // Fallback to simple format if Arabic culture fails
                var now = DateTime.Now;
                lblDateTime.Text = $"{now:dd/MM/yyyy} - {now:HH:mm:ss}";
                System.Diagnostics.Debug.WriteLine($"DateTime update error: {ex.Message}");
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
                _currentChildForm.Dispose();
            }
            
            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void ResetButtonColors()
        {
            var normalColor = Color.FromArgb(51, 51, 76);
            var buttons = new[] { btnDashboard, btnCustomers, btnProducts, btnSales, btnSoldItems, btnSearch, btnInventory, btnAnalysis, btnReports, btnBackup };
            
            foreach (var button in buttons)
            {
                // Reset button properties with explicit styling to override MaterialSkin
                button.BackColor = normalColor;
                button.ForeColor = Color.White;
                button.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.UseVisualStyleBackColor = false;
                
                // Remove custom paint handler
                button.Paint -= Button_Paint;
            }
            
            _activeButton = null; // Clear active button reference
        }

        private void SetActiveButton(Button activeButton)
        {
            ResetButtonColors();
            _activeButton = activeButton; // Store reference for timer updates
            
            // Set active button properties with explicit styling to override MaterialSkin
            activeButton.BackColor = Color.FromArgb(80, 130, 200);
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            activeButton.FlatStyle = FlatStyle.Flat;
            activeButton.FlatAppearance.BorderSize = 0;
            activeButton.UseVisualStyleBackColor = false;
            
            // Override Paint event to ensure color is always correct
            activeButton.Paint -= Button_Paint; // Remove previous handler if exists
            activeButton.Paint += Button_Paint;
            
            activeButton.Invalidate();
            activeButton.Update();
        }

        // Navigation button events
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDashboard);
            OpenChildForm(new DashboardForm(_dataService));
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnCustomers);
            OpenChildForm(new CustomerForm(_dataService));
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnProducts);
            OpenChildForm(new ProductForm(_dataService));
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSales);
            OpenChildForm(new SalesForm(_dataService));
        }

        private void btnSoldItems_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSoldItems);
            OpenChildForm(new SoldItemsForm(_dataService));
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSearch);
            OpenChildForm(new SearchIndexForm(_dataService));
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnInventory);
            OpenChildForm(new InventoryForm(_dataService));
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnAnalysis);
            OpenChildForm(new AnalysisForm(_dataService));
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReports);
            OpenChildForm(new ReportsForm(_dataService));
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnBackup);
            OpenChildForm(new BackupForm(_dataService));
        }
        
        private void btnTestLayout_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnTestLayout);
            OpenChildForm(new TestHorizontalLayout());
        }
        
        private void SetupTabCustomization()
        {
            var contextMenu = new ContextMenuStrip();
            contextMenu.RightToLeft = RightToLeft.Yes;
            
            var customizeMenuItem = new ToolStripMenuItem("⚙️ تخصيص شريط التنقل");
            customizeMenuItem.Click += (s, e) => {
                try
                {
                    var customizationForm = new TabCustomizationForm(_dataService);
                    var result = customizationForm.ShowDialog();
                    
                    if (result == DialogResult.OK)
                    {
                        // Apply the changes immediately without requiring restart
                        ApplyTabConfiguration();
                        
                        MessageBox.Show("تم تطبيق التغييرات بنجاح", "تطبيق الإعدادات",
                            MessageBoxButtons.OK, MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في فتح نافذة التخصيص: {ex.Message}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            };
            
            contextMenu.Items.Add(customizeMenuItem);
            panelSidebar.ContextMenuStrip = contextMenu;
        }
        
        private void ApplyTabConfiguration()
        {
            try
            {
                // Get current tab configuration
                var tabConfig = TabCustomizationForm.GetCurrentTabConfiguration();
                
                // Map tab keys to buttons
                var buttonMap = new Dictionary<string, Button>
                {
                    { "Dashboard", btnDashboard },
                    { "Customers", btnCustomers },
                    { "Products", btnProducts },
                    { "Sales", btnSales },
                    { "SoldItems", btnSoldItems },
                    { "Inventory", btnInventory },
                    { "Search", btnSearch },
                    { "Analysis", btnAnalysis },
                    { "Reports", btnReports },
                    { "Backup", btnBackup }
                };
                
                // First, hide all buttons
                foreach (var button in buttonMap.Values)
                {
                    button.Visible = false;
                }
                
                // Apply visibility and ordering
                int yPosition = 80; // Start after logo panel (80px height)
                
                foreach (var tab in tabConfig.Where(t => t.IsVisible).OrderBy(t => t.Order))
                {
                    if (buttonMap.TryGetValue(tab.Key, out var button))
                    {
                        button.Visible = true;
                        button.Dock = DockStyle.None;
                        button.Location = new Point(0, yPosition);
                        button.Size = new Size(220, 60);
                        button.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                        
                        yPosition += 60; // Move down for next button
                    }
                }
                
                // Refresh the panel
                panelSidebar.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تطبيق إعدادات التبويبات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        // Window control events
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                btnMaximize.Text = "🗗";
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                btnMaximize.Text = "□";
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panelTopbar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _dateTimeTimer?.Stop();
            _dateTimeTimer?.Dispose();
            _colorUpdateTimer?.Stop();
            _colorUpdateTimer?.Dispose();
            _dataService?.Dispose();
            base.OnFormClosing(e);
        }
    }
}