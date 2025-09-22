using System.Text.Json;
using StoreAccountant.Models;

namespace StoreAccountant.Services
{
    public class JsonDataService : IDisposable
    {
        private readonly string _dataFilePath;
        private StoreData _data;
        private readonly JsonSerializerOptions _jsonOptions;

        public JsonDataService()
        {
            var dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDirectory);
            _dataFilePath = Path.Combine(dataDirectory, "StoreData.json");
            
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    var jsonString = File.ReadAllText(_dataFilePath);
                    _data = JsonSerializer.Deserialize<StoreData>(jsonString, _jsonOptions) ?? new StoreData();
                }
                else
                {
                    _data = new StoreData();
                    SaveData();
                }
            }
            catch
            {
                _data = new StoreData();
            }
        }

        private void SaveData()
        {
            try
            {
                var jsonString = JsonSerializer.Serialize(_data, _jsonOptions);
                File.WriteAllText(_dataFilePath, jsonString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save data: {ex.Message}");
            }
        }

        // Categories
        public async Task<List<Category>> GetCategoriesAsync()
        {
            await Task.Delay(1); // Simulate async for compatibility
            return _data.Categories.Where(c => c.IsActive).ToList();
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            await Task.Delay(1);
            return _data.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            await Task.Delay(1);
            return _data.Categories.FirstOrDefault(c => c.CategoryId == id);
        }

        public async Task<bool> CategoryHasProductsAsync(int categoryId)
        {
            await Task.Delay(1);
            return _data.Products.Any(p => p.CategoryId == categoryId && p.IsActive);
        }

        public async Task<bool> AddCategoryAsync(Category category)
        {
            try
            {
                category.CategoryId = _data.Categories.Any() ? _data.Categories.Max(c => c.CategoryId) + 1 : 1;
                category.CreatedDate = DateTime.Now;
                _data.Categories.Add(category);
                SaveData();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            var existing = _data.Categories.FirstOrDefault(c => c.CategoryId == category.CategoryId);
            if (existing == null) return false;
            
            existing.Name = category.Name;
            existing.NameArabic = category.NameArabic;
            existing.Description = category.Description;
            existing.IsActive = category.IsActive;
            SaveData();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = _data.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null) return false;
            
            category.IsActive = false;
            SaveData();
            return true;
        }

        // Customers
        public async Task<List<Customer>> GetCustomersAsync()
        {
            await Task.Delay(1);
            return _data.Customers.Where(c => c.IsActive).ToList();
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            await Task.Delay(1);
            return _data.Customers.Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            await Task.Delay(1);
            return _data.Customers.FirstOrDefault(c => c.CustomerId == id);
        }

        public async Task<bool> AddCustomerAsync(Customer customer)
        {
            try
            {
                customer.CustomerId = _data.Customers.Any() ? _data.Customers.Max(c => c.CustomerId) + 1 : 1;
                customer.CreatedDate = DateTime.Now;
                _data.Customers.Add(customer);
                SaveData();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            var existing = _data.Customers.FirstOrDefault(c => c.CustomerId == customer.CustomerId);
            if (existing == null) return false;
            
            existing.Name = customer.Name;
            existing.NameArabic = customer.NameArabic;
            existing.Phone = customer.Phone;
            existing.Email = customer.Email;
            existing.Address = customer.Address;
            existing.AccountBalance = customer.AccountBalance;
            existing.IsActive = customer.IsActive;
            existing.LastModified = DateTime.Now;
            SaveData();
            return true;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = _data.Customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null) return false;
            
            customer.IsActive = false;
            customer.LastModified = DateTime.Now;
            SaveData();
            return true;
        }

        // Products
        public async Task<List<Product>> GetProductsAsync()
        {
            await Task.Delay(1);
            return _data.Products.Where(p => p.IsActive).ToList();
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            await Task.Delay(1);
            var products = _data.Products.Where(p => p.IsActive).ToList();
            
            // Add category information
            foreach (var product in products)
            {
                var category = _data.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                if (category != null)
                {
                    product.Category = category;
                }
            }
            
            return products.OrderBy(p => p.Name).ToList();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            await Task.Delay(1);
            var product = _data.Products.FirstOrDefault(p => p.ProductId == id);
            if (product != null)
            {
                var category = _data.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                if (category != null)
                {
                    product.Category = category;
                }
            }
            return product;
        }

        public async Task<Product?> GetProductByBarcodeAsync(string barcode)
        {
            await Task.Delay(1);
            var product = _data.Products.FirstOrDefault(p => p.Barcode == barcode && p.IsActive);
            if (product != null)
            {
                var category = _data.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                if (category != null)
                {
                    product.Category = category;
                }
            }
            return product;
        }

        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            await Task.Delay(1);
            var products = _data.Products.Where(p => p.IsActive && p.StockQuantity <= p.MinStockLevel).ToList();
            
            // Add category information
            foreach (var product in products)
            {
                var category = _data.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                if (category != null)
                {
                    product.Category = category;
                }
            }
            
            return products.OrderBy(p => p.StockQuantity).ToList();
        }

        public async Task<bool> AddProductAsync(Product product)
        {
            try
            {
                product.ProductId = _data.Products.Any() ? _data.Products.Max(p => p.ProductId) + 1 : 1;
                product.CreatedDate = DateTime.Now;
                _data.Products.Add(product);
                SaveData();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            var existing = _data.Products.FirstOrDefault(p => p.ProductId == product.ProductId);
            if (existing == null) return false;
            
            existing.Name = product.Name;
            existing.NameArabic = product.NameArabic;
            existing.Description = product.Description;
            existing.SKU = product.SKU;
            existing.Barcode = product.Barcode;
            existing.PurchasePrice = product.PurchasePrice;
            existing.SellingPrice = product.SellingPrice;
            existing.StockQuantity = product.StockQuantity;
            existing.MinStockLevel = product.MinStockLevel;
            existing.Unit = product.Unit;
            existing.CategoryId = product.CategoryId;
            existing.IsActive = product.IsActive;
            existing.LastModified = DateTime.Now;
            SaveData();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = _data.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return false;
            
            product.IsActive = false;
            product.LastModified = DateTime.Now;
            SaveData();
            return true;
        }

        // Sales
        public async Task<List<Sale>> GetSalesAsync()
        {
            await Task.Delay(1);
            return _data.Sales.ToList();
        }

        public async Task<List<Sale>> GetRecentSalesAsync(int days = 30)
        {
            await Task.Delay(1);
            var fromDate = DateTime.Now.AddDays(-days);
            var sales = _data.Sales.Where(s => s.SaleDate >= fromDate).ToList();
            
            // Add customer and product information
            foreach (var sale in sales)
            {
                var customer = _data.Customers.FirstOrDefault(c => c.CustomerId == sale.CustomerId);
                if (customer != null)
                {
                    sale.Customer = customer;
                }
                
                foreach (var item in sale.SaleItems)
                {
                    var product = _data.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product != null)
                    {
                        item.Product = product;
                    }
                }
            }
            
            return sales.OrderByDescending(s => s.SaleDate).ToList();
        }

        public async Task<List<Sale>> GetSalesByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            await Task.Delay(1);
            var sales = _data.Sales.Where(s => s.SaleDate >= fromDate && s.SaleDate <= toDate).ToList();
            
            // Add customer and product information
            foreach (var sale in sales)
            {
                var customer = _data.Customers.FirstOrDefault(c => c.CustomerId == sale.CustomerId);
                if (customer != null)
                {
                    sale.Customer = customer;
                }
                
                foreach (var item in sale.SaleItems)
                {
                    var product = _data.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product != null)
                    {
                        item.Product = product;
                    }
                }
            }
            
            return sales.OrderByDescending(s => s.SaleDate).ToList();
        }

        public async Task<bool> AddSaleAsync(Sale sale)
        {
            try
            {
                sale.SaleId = _data.Sales.Any() ? _data.Sales.Max(s => s.SaleId) + 1 : 1;
                sale.CreatedDate = DateTime.Now;
                sale.SaleDate = DateTime.Now; // Ensure accurate timestamp
                
                // Generate unique sale number
                sale.SaleNumber = GenerateSaleNumber();
                sale.InvoiceNumber = $"INV-{sale.SaleNumber}";
                
                // Assign IDs to sale items
                int saleItemId = 1;
                if (_data.Sales.Any())
                {
                    saleItemId = _data.Sales.SelectMany(s => s.SaleItems).Any() ? 
                        _data.Sales.SelectMany(s => s.SaleItems).Max(si => si.SaleItemId) + 1 : 1;
                }
                
                foreach (var item in sale.SaleItems)
                {
                    item.SaleItemId = saleItemId++;
                    item.SaleId = sale.SaleId;
                }
                
                // Update stock quantities
                foreach (var item in sale.SaleItems)
                {
                    var product = _data.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                        product.LastModified = DateTime.Now;
                    }
                }
                
                _data.Sales.Add(sale);
                SaveData();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteSaleAsync(int saleId)
        {
            try
            {
                var sale = _data.Sales.FirstOrDefault(s => s.SaleId == saleId);
                if (sale == null) return false;
                
                // Restore stock quantities
                foreach (var item in sale.SaleItems)
                {
                    var product = _data.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                        product.LastModified = DateTime.Now;
                    }
                }
                
                // Remove sale and its items
                _data.Sales.Remove(sale);
                SaveData();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Sale?> GetSaleByIdAsync(int saleId)
        {
            await Task.Delay(1);
            var sale = _data.Sales.FirstOrDefault(s => s.SaleId == saleId);
            if (sale != null)
            {
                // Add customer and product information
                var customer = _data.Customers.FirstOrDefault(c => c.CustomerId == sale.CustomerId);
                if (customer != null)
                {
                    sale.Customer = customer;
                }
                
                foreach (var item in sale.SaleItems)
                {
                    var product = _data.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product != null)
                    {
                        item.Product = product;
                    }
                }
            }
            return sale;
        }

        private string GenerateSaleNumber()
        {
            var today = DateTime.Now;
            var year = today.Year.ToString().Substring(2); // Last 2 digits
            var month = today.Month.ToString("00");
            var day = today.Day.ToString("00");
            
            // Get the next sequential number for today
            var todaySales = _data.Sales.Where(s => s.SaleDate.Date == today.Date).ToList();
            var nextNumber = todaySales.Count + 1;
            
            return $"{year}{month}{day}{nextNumber:D3}";
        }

        // Dashboard stats
        public async Task<Dictionary<string, object>> GetDashboardStatsAsync()
        {
            await Task.Delay(1);
            
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            
            var todaySales = _data.Sales
                .Where(s => s.CreatedDate.Date == today)
                .Sum(s => s.TotalAmount);

            var monthSales = _data.Sales
                .Where(s => s.CreatedDate >= startOfMonth)
                .Sum(s => s.TotalAmount);

            var totalProducts = _data.Products.Count(p => p.IsActive);
            var lowStockCount = _data.Products.Count(p => p.IsActive && p.StockQuantity <= 5);
            var totalCustomers = _data.Customers.Count(c => c.IsActive);

            return new Dictionary<string, object>
            {
                ["TodaySales"] = todaySales,
                ["MonthSales"] = monthSales,
                ["TotalProducts"] = totalProducts,
                ["LowStockCount"] = lowStockCount,
                ["TotalCustomers"] = totalCustomers
            };
        }

        // Simple backup - just copy the JSON file
        public bool CreateBackup(string backupPath)
        {
            try
            {
                if (!File.Exists(_dataFilePath)) return false;
                
                var backupDir = Path.GetDirectoryName(backupPath);
                if (!Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir!);
                }
                
                File.Copy(_dataFilePath, backupPath, true);
                return File.Exists(backupPath);
            }
            catch
            {
                return false;
            }
        }

        // Simple restore - replace the JSON file
        public bool RestoreBackup(string backupPath)
        {
            try
            {
                if (!File.Exists(backupPath)) return false;
                
                File.Copy(backupPath, _dataFilePath, true);
                LoadData(); // Reload the data
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task EnsureDefaultDataAsync()
        {
            await Task.Delay(1);
            // For JSON storage, we don't need to ensure default data
            // The system starts with empty data as requested
        }

        public async Task<bool> AdjustInventoryAsync(int productId, int newQuantity, string notes)
        {
            await Task.Delay(1);
            try
            {
                var product = _data.Products.FirstOrDefault(p => p.ProductId == productId);
                if (product != null)
                {
                    product.StockQuantity = newQuantity;
                    product.LastModified = DateTime.Now;
                    SaveData();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            // Nothing to dispose for JSON files
        }
    }

    // Data structure for JSON storage
    public class StoreData
    {
        public List<Category> Categories { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Sale> Sales { get; set; } = new();
    }
}