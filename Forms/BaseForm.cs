using MaterialSkin;
using MaterialSkin.Controls;
using StoreAccountant.Services;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class BaseForm : MaterialForm
    {
        protected readonly JsonDataService _dataService;

        public BaseForm(JsonDataService dataService)
        {
            _dataService = dataService;
            InitializeComponent();
            ApplyMaterialTheme();
        }

        private void ApplyMaterialTheme()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700, Primary.Blue500,
                Accent.Blue400, TextShade.WHITE);
        }

        protected void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BaseForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "BaseForm";
            this.ResumeLayout(false);
        }

        protected virtual void SetupResponsiveLayout()
        {
            // Base implementation for responsive layouts
            this.Resize += (sender, e) => OnFormResize();
        }

        protected virtual void OnFormResize()
        {
            // Override in derived classes for specific resize behavior
        }

        protected virtual async Task ShowMessageAsync(string message, string title = "تنبيه", MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            await Task.Run(() => 
            {
                MessageBox.Show(message, title, MessageBoxButtons.OK, icon,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            });
        }

        protected virtual bool ValidateRequiredField(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show($"حقل {fieldName} مطلوب", "تحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                return false;
            }
            return true;
        }

        protected virtual void SetFormIcon()
        {
            // Set a default icon for all forms
            // This would require adding an icon resource
        }
    }
}