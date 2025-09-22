using StoreAccountant.Services;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class ReportsForm : BaseForm
    {
        // Multipliers for responsive layout
        private float _horizontalMultiplier = 1.0f;
        private float _verticalMultiplier = 1.0f;
        
        // Base dimensions
        private const int BASE_MARGIN = 20;
        private const int BASE_SPACING = 10;
        private const int BASE_FEATURE_HEIGHT = 30;
        
        public ReportsForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            this.Text = "التقارير";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = LayoutHelper.Colors.Background;
            this.Size = new Size(1200, 800);
            this.WindowState = FormWindowState.Maximized;
            
            // Set up responsive layout
            this.Resize += ReportsForm_Resize;
            
            CreateControls();
            AdjustMultipliers();
        }
        
        private void CreateControls()
        {
            // Title label with multiplier-based positioning
            var lblTitle = new Label
            {
                Text = "التقارير",
                Font = LayoutHelper.Fonts.Header1,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = ScaleVertical(70),
                BackColor = LayoutHelper.Colors.CardBackground,
                Padding = new Padding(ScaleHorizontal(15))
            };
            
            // Main content panel
            var panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(ScaleHorizontal(BASE_MARGIN)),
                BackColor = LayoutHelper.Colors.Background
            };
            
            // Message label with multiplier-based positioning
            var lblMessage = new Label
            {
                Text = "سيتم تطوير شاشة التقارير قريباً\n" +
                       "ستتضمن: تقارير المبيعات، المخزون، والعملاء",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Font = LayoutHelper.Fonts.BodyLarge,
                ForeColor = LayoutHelper.Colors.TextSecondary,
                Padding = new Padding(ScaleHorizontal(BASE_SPACING))
            };
            
            // Feature list panel
            var panelFeatures = CreateFeaturesPanel();
            
            panelMain.Controls.Add(lblMessage);
            panelMain.Controls.Add(panelFeatures);
            
            this.Controls.Add(panelMain);
            this.Controls.Add(lblTitle);
        }
        
        private Panel CreateFeaturesPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = ScaleVertical(250),
                BackColor = LayoutHelper.Colors.CardBackground,
                Padding = new Padding(ScaleHorizontal(BASE_MARGIN)),
                Margin = new Padding(ScaleHorizontal(BASE_SPACING))
            };
            
            // Apply card styling
            LayoutHelper.StyleCardPanel(panel);
            
            // Features title
            var lblFeaturesTitle = new Label
            {
                Text = "الميزات القادمة:",
                Location = new Point(ScaleHorizontal(BASE_MARGIN), ScaleVertical(BASE_SPACING)),
                Size = new Size(ScaleHorizontal(250), ScaleVertical(BASE_FEATURE_HEIGHT)),
                Font = LayoutHelper.Fonts.Header2,
                ForeColor = LayoutHelper.Colors.Primary
            };
            
            // Feature 1
            var lblFeature1 = new Label
            {
                Text = "📊 تقارير المبيعات الشهرية والأسبوعية",
                Location = new Point(ScaleHorizontal(BASE_MARGIN * 2), ScaleVertical(50)),
                Size = new Size(ScaleHorizontal(400), ScaleVertical(BASE_FEATURE_HEIGHT)),
                Font = LayoutHelper.Fonts.Body
            };
            
            // Feature 2
            var lblFeature2 = new Label
            {
                Text = "📦 تقارير المخزون والمنتجات الأكثر مبيعاً",
                Location = new Point(ScaleHorizontal(BASE_MARGIN * 2), ScaleVertical(90)),
                Size = new Size(ScaleHorizontal(400), ScaleVertical(BASE_FEATURE_HEIGHT)),
                Font = LayoutHelper.Fonts.Body
            };
            
            // Feature 3
            var lblFeature3 = new Label
            {
                Text = "👥 تقارير العملاء والمشتريات المتكررة",
                Location = new Point(ScaleHorizontal(BASE_MARGIN * 2), ScaleVertical(130)),
                Size = new Size(ScaleHorizontal(400), ScaleVertical(BASE_FEATURE_HEIGHT)),
                Font = LayoutHelper.Fonts.Body
            };
            
            // Feature 4
            var lblFeature4 = new Label
            {
                Text = "📈 تحليلات البيانات والإحصائيات",
                Location = new Point(ScaleHorizontal(BASE_MARGIN * 2), ScaleVertical(170)),
                Size = new Size(ScaleHorizontal(400), ScaleVertical(BASE_FEATURE_HEIGHT)),
                Font = LayoutHelper.Fonts.Body
            };
            
            // Feature 5
            var lblFeature5 = new Label
            {
                Text = "💾 تصدير التقارير بتنسيقات متعددة",
                Location = new Point(ScaleHorizontal(BASE_MARGIN * 2), ScaleVertical(210)),
                Size = new Size(ScaleHorizontal(400), ScaleVertical(BASE_FEATURE_HEIGHT)),
                Font = LayoutHelper.Fonts.Body
            };
            
            panel.Controls.AddRange(new Control[] {
                lblFeaturesTitle,
                lblFeature1,
                lblFeature2,
                lblFeature3,
                lblFeature4,
                lblFeature5
            });
            
            return panel;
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
        
        private float ScaleFontSize(float fontSize)
        {
            // Simple scaling for font size
            return fontSize * (_horizontalMultiplier + _verticalMultiplier) / 2;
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
        private void ReportsForm_Resize(object sender, EventArgs e)
        {
            AdjustMultipliers();
            // Could add more dynamic adjustments here if needed
        }
    }
}
