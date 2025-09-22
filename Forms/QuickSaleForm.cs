using StoreAccountant.Services;
using System.Drawing;

namespace StoreAccountant.Forms
{
    public partial class QuickSaleForm : BaseForm
    {
        public QuickSaleForm(JsonDataService dataService) : base(dataService)
        {
            InitializeComponent();
        }

        private new void InitializeComponent()
        {
            base.InitializeComponent();
            // Component initialization is handled in the Load event
        }

        private void QuickSaleForm_Load(object sender, EventArgs e)
        {
            // Simple quick sale implementation
            this.Text = "بيع سريع";
            this.RightToLeft = RightToLeft.Yes;
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            
            var lblMessage = new Label
            {
                Text = "سيتم تطوير نظام البيع السريع قريباً",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular)
            };
            
            var btnOK = new Button
            {
                Text = "موافق",
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Bottom,
                Height = 40
            };
            
            this.Controls.Add(lblMessage);
            this.Controls.Add(btnOK);
        }
    }
}