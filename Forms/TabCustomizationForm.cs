using StoreAccountant.Services;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class TabCustomizationForm : BaseForm
    {
        private List<TabInfo> _tabInfos = new List<TabInfo>();
        
        private CheckedListBox checkedListBoxTabs;
        private Button btnMoveUp;
        private Button btnMoveDown;
        private Button btnSave;
        private Button btnCancel;
        private Button btnReset;

        public TabCustomizationForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "تخصيص شريط التنقل";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.White;
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            
            CreateControls();
            LoadTabSettings();
        }
        
        private void CreateControls()
        {
            var lblTitle = new Label
            {
                Text = "إعدادات شريط التنقل",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(200, 30),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            
            var lblInstructions = new Label
            {
                Text = "يمكنك إخفاء/إظهار التبويبات وإعادة ترتيبها حسب تفضيلك:",
                Location = new Point(20, 60),
                Size = new Size(400, 40),
                Font = new Font("Segoe UI", 10F)
            };
            
            checkedListBoxTabs = new CheckedListBox
            {
                Location = new Point(20, 110),
                Size = new Size(300, 350),
                Font = new Font("Segoe UI", 11F),
                CheckOnClick = true
            };
            
            btnMoveUp = new Button
            {
                Text = "⬆️ تحريك لأعلى",
                Location = new Point(340, 110),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnMoveDown = new Button
            {
                Text = "⬇️ تحريك لأسفل",
                Location = new Point(340, 160),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnReset = new Button
            {
                Text = "🔄 الإعدادات الافتراضية",
                Location = new Point(340, 210),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            
            btnSave = new Button
            {
                Text = "💾 حفظ الإعدادات",
                Location = new Point(250, 480),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            
            btnCancel = new Button
            {
                Text = "❌ إلغاء",
                Location = new Point(380, 480),
                Size = new Size(80, 40),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F)
            };
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblInstructions, checkedListBoxTabs,
                btnMoveUp, btnMoveDown, btnReset, btnSave, btnCancel
            });
            
            // Event handlers
            btnMoveUp.Click += BtnMoveUp_Click;
            btnMoveDown.Click += BtnMoveDown_Click;
            btnReset.Click += BtnReset_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();
        }
        
        private void LoadTabSettings()
        {
            // Initialize default tab order and visibility
            _tabInfos = new List<TabInfo>
            {
                new TabInfo { Name = "الرئيسية", Key = "Dashboard", IsVisible = true, Order = 0, Icon = "🏠" },
                new TabInfo { Name = "العملاء", Key = "Customers", IsVisible = true, Order = 1, Icon = "👥" },
                new TabInfo { Name = "المنتجات", Key = "Products", IsVisible = true, Order = 2, Icon = "🛍️" },
                new TabInfo { Name = "المبيعات", Key = "Sales", IsVisible = true, Order = 3, Icon = "💰" },
                new TabInfo { Name = "الأصناف المباعة", Key = "SoldItems", IsVisible = true, Order = 4, Icon = "📈" },
                new TabInfo { Name = "المخزون", Key = "Inventory", IsVisible = true, Order = 5, Icon = "📦" },
                new TabInfo { Name = "البحث المتقدم", Key = "Search", IsVisible = true, Order = 6, Icon = "🔍" },
                new TabInfo { Name = "تحليل البيانات", Key = "Analysis", IsVisible = true, Order = 7, Icon = "📈" },
                new TabInfo { Name = "التقارير", Key = "Reports", IsVisible = true, Order = 8, Icon = "📊" },
                new TabInfo { Name = "النسخ الاحتياطي", Key = "Backup", IsVisible = true, Order = 9, Icon = "🔄" }
            };
            
            // Load from settings if available
            LoadUserSettings();
            
            RefreshTabList();
        }
        
        private void LoadUserSettings()
        {
            try
            {
                // Load settings from JSON file
                var appDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                var settingsPath = Path.Combine(appDataPath, "TabSettings.json");
                
                if (File.Exists(settingsPath))
                {
                    var settingsJson = File.ReadAllText(settingsPath);
                    if (!string.IsNullOrEmpty(settingsJson))
                    {
                        var savedSettings = System.Text.Json.JsonSerializer.Deserialize<List<TabInfo>>(settingsJson);
                        if (savedSettings != null && savedSettings.Count == _tabInfos.Count)
                        {
                            // Apply saved settings while preserving the order
                            for (int i = 0; i < _tabInfos.Count; i++)
                            {
                                var savedTab = savedSettings.FirstOrDefault(s => s.Key == _tabInfos[i].Key);
                                if (savedTab != null)
                                {
                                    _tabInfos[i].IsVisible = savedTab.IsVisible;
                                    _tabInfos[i].Order = savedTab.Order;
                                }
                            }
                            
                            // Sort by order
                            _tabInfos = _tabInfos.OrderBy(t => t.Order).ToList();
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Use defaults if loading fails
            }
        }
        
        private void RefreshTabList()
        {
            checkedListBoxTabs.Items.Clear();
            
            foreach (var tab in _tabInfos.OrderBy(t => t.Order))
            {
                var displayText = $"{tab.Icon} {tab.Name}";
                checkedListBoxTabs.Items.Add(new TabDisplayItem { TabInfo = tab, DisplayText = displayText }, tab.IsVisible);
            }
        }
        
        private void BtnMoveUp_Click(object sender, EventArgs e)
        {
            var selectedIndex = checkedListBoxTabs.SelectedIndex;
            if (selectedIndex > 0)
            {
                var item = (TabDisplayItem)checkedListBoxTabs.Items[selectedIndex];
                var upperItem = (TabDisplayItem)checkedListBoxTabs.Items[selectedIndex - 1];
                
                // Swap orders
                var tempOrder = item.TabInfo.Order;
                item.TabInfo.Order = upperItem.TabInfo.Order;
                upperItem.TabInfo.Order = tempOrder;
                
                RefreshTabList();
                checkedListBoxTabs.SelectedIndex = selectedIndex - 1;
            }
        }
        
        private void BtnMoveDown_Click(object sender, EventArgs e)
        {
            var selectedIndex = checkedListBoxTabs.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < checkedListBoxTabs.Items.Count - 1)
            {
                var item = (TabDisplayItem)checkedListBoxTabs.Items[selectedIndex];
                var lowerItem = (TabDisplayItem)checkedListBoxTabs.Items[selectedIndex + 1];
                
                // Swap orders
                var tempOrder = item.TabInfo.Order;
                item.TabInfo.Order = lowerItem.TabInfo.Order;
                lowerItem.TabInfo.Order = tempOrder;
                
                RefreshTabList();
                checkedListBoxTabs.SelectedIndex = selectedIndex + 1;
            }
        }
        
        private void BtnReset_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("هل تريد إعادة تعيين جميع الإعدادات للوضع الافتراضي؟",
                "تأكيد الإعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);
                
            if (result == DialogResult.Yes)
            {
                // Reset to defaults
                for (int i = 0; i < _tabInfos.Count; i++)
                {
                    _tabInfos[i].IsVisible = true;
                    _tabInfos[i].Order = i;
                }
                RefreshTabList();
                MessageBox.Show("تم إعادة تعيين الإعدادات بنجاح", "تم",
                    MessageBoxButtons.OK, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Update visibility based on checked items
                for (int i = 0; i < checkedListBoxTabs.Items.Count; i++)
                {
                    var item = (TabDisplayItem)checkedListBoxTabs.Items[i];
                    item.TabInfo.IsVisible = checkedListBoxTabs.GetItemChecked(i);
                }
                
                // Save settings (in a real app, save to database or config)
                SaveUserSettings();
                
                MessageBox.Show("تم حفظ إعدادات التنقل بنجاح\nيرجى إعادة تشغيل التطبيق لتطبيق التغييرات",
                    "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ الإعدادات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private void SaveUserSettings()
        {
            try
            {
                // Save to JSON file in application directory
                var appDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                Directory.CreateDirectory(appDataPath);
                var settingsPath = Path.Combine(appDataPath, "TabSettings.json");
                
                var settingsJson = System.Text.Json.JsonSerializer.Serialize(_tabInfos, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(settingsPath, settingsJson);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ الإعدادات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        public List<TabInfo> GetTabConfiguration()
        {
            return _tabInfos.OrderBy(t => t.Order).ToList();
        }
        
        public static List<TabInfo> GetCurrentTabConfiguration()
        {
            try
            {
                var appDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                var settingsPath = Path.Combine(appDataPath, "TabSettings.json");
                
                if (File.Exists(settingsPath))
                {
                    var settingsJson = File.ReadAllText(settingsPath);
                    if (!string.IsNullOrEmpty(settingsJson))
                    {
                        var savedSettings = System.Text.Json.JsonSerializer.Deserialize<List<TabInfo>>(settingsJson);
                        if (savedSettings != null)
                        {
                            return savedSettings.OrderBy(t => t.Order).ToList();
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return defaults if loading fails
            }
            
            // Return default configuration
            return new List<TabInfo>
            {
                new TabInfo { Name = "الرئيسية", Key = "Dashboard", IsVisible = true, Order = 0, Icon = "🏠" },
                new TabInfo { Name = "العملاء", Key = "Customers", IsVisible = true, Order = 1, Icon = "👥" },
                new TabInfo { Name = "المنتجات", Key = "Products", IsVisible = true, Order = 2, Icon = "🛍️" },
                new TabInfo { Name = "المبيعات", Key = "Sales", IsVisible = true, Order = 3, Icon = "💰" },
                new TabInfo { Name = "الأصناف المباعة", Key = "SoldItems", IsVisible = true, Order = 4, Icon = "📈" },
                new TabInfo { Name = "المخزون", Key = "Inventory", IsVisible = true, Order = 5, Icon = "📦" },
                new TabInfo { Name = "البحث المتقدم", Key = "Search", IsVisible = true, Order = 6, Icon = "🔍" },
                new TabInfo { Name = "تحليل البيانات", Key = "Analysis", IsVisible = true, Order = 7, Icon = "📈" },
                new TabInfo { Name = "التقارير", Key = "Reports", IsVisible = true, Order = 8, Icon = "📊" },
                new TabInfo { Name = "النسخ الاحتياطي", Key = "Backup", IsVisible = true, Order = 9, Icon = "🔄" }
            };
        }
    }
    
    public class TabInfo
    {
        public string Name { get; set; } = "";
        public string Key { get; set; } = "";
        public bool IsVisible { get; set; } = true;
        public int Order { get; set; } = 0;
        public string Icon { get; set; } = "";
    }
    
    public class TabDisplayItem
    {
        public TabInfo TabInfo { get; set; } = new TabInfo();
        public string DisplayText { get; set; } = "";
        
        public override string ToString()
        {
            return DisplayText;
        }
    }
}