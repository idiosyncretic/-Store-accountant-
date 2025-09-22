using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace StoreAccountant.Forms
{
    public partial class TestHorizontalLayout : MaterialForm
    {
        private float _horizontalMultiplier = 1.0f;
        private float _verticalMultiplier = 1.0f;
        
        // Base dimensions
        private const int BASE_CONTROL_HEIGHT = 30;

        public TestHorizontalLayout()
        {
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
            this.Text = "Test Horizontal Layout";
            this.RightToLeft = RightToLeft.Yes;
            this.BackColor = Color.FromArgb(240, 242, 247);
            this.Size = new Size(800, 600);
            
            CreateControls();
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
        
        private void CreateControls()
        {
            // Main panel
            var panelTop = new Panel { Dock = DockStyle.Top, Height = ScaleVertical(200), BackColor = Color.White };
            
            // Controls arranged horizontally in rows
            // First row: Category and Search
            var lblCategory = new MaterialLabel { Text = "الفئة:", Location = new Point(ScaleHorizontal(10), ScaleVertical(20)), Size = ScaleSize(50, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            var cmbCategory = new MaterialComboBox { Location = new Point(ScaleHorizontal(70), ScaleVertical(20)), Size = ScaleSize(120, BASE_CONTROL_HEIGHT), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            
            var lblProductSearch = new MaterialLabel { Text = "البحث:", Location = new Point(ScaleHorizontal(200), ScaleVertical(20)), Size = ScaleSize(50, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            var txtProductSearch = new MaterialTextBox { Location = new Point(ScaleHorizontal(260), ScaleVertical(20)), Size = ScaleSize(160, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), Hint = "ابحث عن منتج..." };
            
            // Second row: Product, Quantity, and Add button
            var lblProduct = new MaterialLabel { Text = "المنتج:", Location = new Point(ScaleHorizontal(10), ScaleVertical(60)), Size = ScaleSize(60, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            var cmbProduct = new MaterialComboBox { Location = new Point(ScaleHorizontal(80), ScaleVertical(60)), Size = ScaleSize(260, BASE_CONTROL_HEIGHT), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            
            var lblQuantity = new MaterialLabel { Text = "الكمية:", Location = new Point(ScaleHorizontal(350), ScaleVertical(60)), Size = ScaleSize(50, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleRight };
            var nudQuantity = new NumericUpDown { Location = new Point(ScaleHorizontal(410), ScaleVertical(60)), Size = ScaleSize(70, BASE_CONTROL_HEIGHT), Font = new Font("Segoe UI", 10F), Minimum = 1, Maximum = 9999, Value = 1 };
            
            var btnAddProduct = new MaterialButton { 
                Text = "إضافة المنتج ➤", 
                Location = new Point(ScaleHorizontal(500), ScaleVertical(60)), 
                Size = ScaleSize(150, BASE_CONTROL_HEIGHT), 
                Type = MaterialButton.MaterialButtonType.Contained,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            
            panelTop.Controls.AddRange(new Control[] { lblCategory, cmbCategory, lblProductSearch, txtProductSearch, lblProduct, cmbProduct, lblQuantity, nudQuantity, btnAddProduct });
            
            this.Controls.Add(panelTop);
        }
    }
}