using System.Drawing;
using System.Windows.Forms;

namespace StoreAccountant.Forms
{
    public static class LayoutHelper
    {
        // Responsive breakpoints
        public const int SmallScreenWidth = 800;
        public const int MediumScreenWidth = 1200;
        
        // Common control sizes
        public static class ControlSizes
        {
            public static Size LargeButton = new Size(150, 40);
            public static Size MediumButton = new Size(120, 35);
            public static Size SmallButton = new Size(100, 30);
            public static Size TextBox = new Size(200, 25);
            public static Size LargeTextBox = new Size(300, 25);
        }
        
        // Color palette for modern design
        public static class Colors
        {
            public static Color Primary = Color.FromArgb(25, 118, 210); // Blue
            public static Color PrimaryLight = Color.FromArgb(66, 165, 245);
            public static Color PrimaryDark = Color.FromArgb(21, 101, 192);
            public static Color Secondary = Color.FromArgb(255, 152, 0); // Orange
            public static Color Success = Color.FromArgb(76, 175, 80); // Green
            public static Color Warning = Color.FromArgb(255, 152, 0); // Orange
            public static Color Error = Color.FromArgb(244, 67, 54); // Red
            public static Color Background = Color.FromArgb(245, 247, 250);
            public static Color CardBackground = Color.White;
            public static Color TextPrimary = Color.FromArgb(33, 33, 33);
            public static Color TextSecondary = Color.FromArgb(117, 117, 117);
        }
        
        // Font styles
        public static class Fonts
        {
            public static Font Header1 = new Font("Segoe UI", 16, FontStyle.Bold);
            public static Font Header2 = new Font("Segoe UI", 14, FontStyle.Bold);
            public static Font Header3 = new Font("Segoe UI", 12, FontStyle.Bold);
            public static Font BodyLarge = new Font("Segoe UI", 11);
            public static Font Body = new Font("Segoe UI", 10);
            public static Font BodySmall = new Font("Segoe UI", 9);
            public static Font Button = new Font("Segoe UI", 10, FontStyle.Bold);
        }
        
        // Apply modern styling to a button
        public static void StyleButton(Button button, ButtonType type = ButtonType.Primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = Fonts.Button;
            button.Size = ControlSizes.MediumButton;
            button.ForeColor = Color.White;
            
            switch (type)
            {
                case ButtonType.Primary:
                    button.BackColor = Colors.Primary;
                    break;
                case ButtonType.Secondary:
                    button.BackColor = Colors.Secondary;
                    break;
                case ButtonType.Success:
                    button.BackColor = Colors.Success;
                    break;
                case ButtonType.Warning:
                    button.BackColor = Colors.Warning;
                    break;
                case ButtonType.Error:
                    button.BackColor = Colors.Error;
                    break;
                default:
                    button.BackColor = Colors.Primary;
                    break;
            }
        }
        
        // Apply modern styling to a panel
        public static void StyleCardPanel(Panel panel)
        {
            panel.BackColor = Colors.CardBackground;
            panel.Padding = new Padding(15);
            panel.Margin = new Padding(10);
            panel.BorderStyle = BorderStyle.FixedSingle;
        }
        
        // Apply modern styling to a group box
        public static void StyleGroupBox(GroupBox groupBox)
        {
            groupBox.BackColor = Colors.CardBackground;
            groupBox.Padding = new Padding(15);
            groupBox.Margin = new Padding(10);
            groupBox.Font = Fonts.Header3;
            groupBox.ForeColor = Colors.Primary;
            groupBox.FlatStyle = FlatStyle.Flat;
        }
        
        // Create a responsive data grid view
        public static DataGridView CreateModernDataGridView()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Colors.CardBackground,
                GridColor = Colors.PrimaryLight,
                ForeColor = Colors.TextPrimary,
                Font = Fonts.Body,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 }
            };
            
            // Style the header
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle
            {
                BackColor = Colors.Primary,
                ForeColor = Color.White,
                Font = Fonts.Body,
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            dgv.ColumnHeadersDefaultCellStyle = headerStyle;
            
            return dgv;
        }
        
        // Create a modern text box with placeholder
        public static TextBox CreateModernTextBox(string placeholder = "")
        {
            var textBox = new TextBox
            {
                Font = Fonts.Body,
                Size = ControlSizes.TextBox,
                ForeColor = Colors.TextPrimary,
                BackColor = Colors.CardBackground
            };
            
            if (!string.IsNullOrEmpty(placeholder))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Colors.TextSecondary;
                textBox.Enter += (sender, e) => {
                    if (textBox.Text == placeholder)
                    {
                        textBox.Text = "";
                        textBox.ForeColor = Colors.TextPrimary;
                    }
                };
                textBox.Leave += (sender, e) => {
                    if (string.IsNullOrEmpty(textBox.Text))
                    {
                        textBox.Text = placeholder;
                        textBox.ForeColor = Colors.TextSecondary;
                    }
                };
            }
            
            return textBox;
        }
        
        // Create a responsive layout panel
        public static TableLayoutPanel CreateResponsiveTableLayoutPanel()
        {
            return new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = Colors.Background
            };
        }
        
        // Determine screen size category
        public static ScreenSize GetScreenSize(Form form)
        {
            int width = form.Width;
            if (width < SmallScreenWidth)
                return ScreenSize.Small;
            else if (width < MediumScreenWidth)
                return ScreenSize.Medium;
            else
                return ScreenSize.Large;
        }
        
        // Adjust layout based on screen size
        public static void AdjustForScreenSize(Form form, Action<ScreenSize> layoutAdjustment)
        {
            ScreenSize screenSize = GetScreenSize(form);
            layoutAdjustment(screenSize);
        }
    }
    
    // Enums for styling
    public enum ButtonType
    {
        Primary,
        Secondary,
        Success,
        Warning,
        Error
    }
    
    public enum ScreenSize
    {
        Small,
        Medium,
        Large
    }
}