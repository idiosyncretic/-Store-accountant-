using StoreAccountant.Forms;
using StoreAccountant.Services;
using System.Globalization;

namespace StoreAccountant
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configure application for Arabic/RTL support
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Set culture for Arabic formatting but use Gregorian calendar
            var culture = new CultureInfo("ar-SA");
            culture.DateTimeFormat.Calendar = new GregorianCalendar(); // Use Gregorian calendar instead of Hijri
            culture.NumberFormat.CurrencySymbol = "د.ع"; // Iraqi Dinar
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            
            // Configure high DPI support
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            
            try
            {
                // Initialize JSON data service
                InitializeJsonDataService();
                
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                // Log the full exception details to a file
                try
                {
                    var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "error.log");
                    var errorDetails = $"Error occurred at: {DateTime.Now}{Environment.NewLine}" +
                                      $"Message: {ex.Message}{Environment.NewLine}" +
                                      $"Stack Trace: {ex.StackTrace}{Environment.NewLine}" +
                                      $"Inner Exception: {ex.InnerException?.Message}{Environment.NewLine}" +
                                      new string('=', 50) + Environment.NewLine;
                    
                    File.AppendAllText(logPath, errorDetails);
                }
                catch
                {
                    // If we can't write to log, at least show the message box
                }
                
                MessageBox.Show($"خطأ في تشغيل التطبيق: {ex.Message}{Environment.NewLine}{Environment.NewLine}تفاصيل الخطأ محفوظة في ملف error.log", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
        
        private static void InitializeJsonDataService()
        {
            try
            {
                // Create data directory if it doesn't exist
                var dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(dataDirectory))
                {
                    Directory.CreateDirectory(dataDirectory);
                }
                
                // Test JSON data service initialization
                using var jsonService = new JsonDataService();
                System.Diagnostics.Debug.WriteLine("JSON data service initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON data service initialization error: {ex}");
                throw new InvalidOperationException($"فشل في تهيئة نظام البيانات: {ex.Message}", ex);
            }
        }
    }
}