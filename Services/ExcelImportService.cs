using OfficeOpenXml;
using StoreAccountant.Data;
using StoreAccountant.Models;

namespace StoreAccountant.Services
{
    public class ExcelImportService
    {
        private readonly DatabaseService _databaseService;

        public ExcelImportService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public ExcelImportService() : this(new DatabaseService())
        {
        }

        public async Task<ImportResult> ImportDataFromExcelAsync(string filePath)
        {
            var result = new ImportResult();
            
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                
                using var package = new ExcelPackage(new FileInfo(filePath));
                
                // Import Categories first
                await ImportCategoriesAsync(package, result);
                
                // Then import Products
                await ImportProductsAsync(package, result);
                
                // Import Customers
                await ImportCustomersAsync(package, result);
                
                // Import Suppliers
                await ImportSuppliersAsync(package, result);
                
                result.Success = true;
                result.Message = $"Import completed successfully. " +
                               $"Categories: {result.CategoriesImported}, " +
                               $"Products: {result.ProductsImported}, " +
                               $"Customers: {result.CustomersImported}, " +
                               $"Suppliers: {result.SuppliersImported}";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Import failed: {ex.Message}";
            }
            
            return result;
        }

        private async Task ImportCategoriesAsync(ExcelPackage package, ImportResult result)
        {
            var worksheet = package.Workbook.Worksheets.FirstOrDefault(w => 
                w.Name.Contains("Category", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("Categories", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("فئة", StringComparison.OrdinalIgnoreCase));

            if (worksheet == null)
            {
                // Create default categories if no category sheet exists
                await CreateDefaultCategoriesAsync(result);
                return;
            }

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1) return; // No data rows

            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var name = worksheet.Cells[row, 1].Text?.Trim();
                    var nameArabic = worksheet.Cells[row, 2].Text?.Trim();
                    var description = worksheet.Cells[row, 3].Text?.Trim();

                    if (string.IsNullOrEmpty(name)) continue;

                    var category = new Category
                    {
                        Name = name,
                        NameArabic = nameArabic ?? "",
                        Description = description ?? "",
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    if (await _databaseService.AddCategoryAsync(category))
                    {
                        result.CategoriesImported++;
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error importing category at row {row}: {ex.Message}");
                }
            }
        }

        private async Task ImportProductsAsync(ExcelPackage package, ImportResult result)
        {
            var worksheet = package.Workbook.Worksheets.FirstOrDefault(w => 
                w.Name.Contains("Product", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("Item", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("منتج", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("المنتجات", StringComparison.OrdinalIgnoreCase)) 
                ?? package.Workbook.Worksheets.FirstOrDefault();

            if (worksheet == null) return;

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1) return;

            // Get available categories for mapping
            var categories = await _databaseService.GetAllCategoriesAsync();
            var defaultCategory = categories.FirstOrDefault() ?? 
                new Category { CategoryId = 1, Name = "General", NameArabic = "عام" };

            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var name = worksheet.Cells[row, 1].Text?.Trim();
                    var nameArabic = worksheet.Cells[row, 2].Text?.Trim();
                    var description = worksheet.Cells[row, 3].Text?.Trim();
                    var sku = worksheet.Cells[row, 4].Text?.Trim();
                    var barcode = worksheet.Cells[row, 5].Text?.Trim();
                    
                    if (!decimal.TryParse(worksheet.Cells[row, 6].Text, out decimal purchasePrice))
                        purchasePrice = 0;
                    
                    if (!decimal.TryParse(worksheet.Cells[row, 7].Text, out decimal sellingPrice))
                        sellingPrice = 0;
                    
                    if (!int.TryParse(worksheet.Cells[row, 8].Text, out int stockQuantity))
                        stockQuantity = 0;
                    
                    if (!int.TryParse(worksheet.Cells[row, 9].Text, out int minStockLevel))
                        minStockLevel = 5; // Default minimum stock
                    
                    var unit = worksheet.Cells[row, 10].Text?.Trim();
                    var categoryName = worksheet.Cells[row, 11].Text?.Trim();

                    if (string.IsNullOrEmpty(name)) continue;

                    // Find category by name
                    var category = categories.FirstOrDefault(c => 
                        c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase) ||
                        c.NameArabic.Equals(categoryName, StringComparison.OrdinalIgnoreCase)) 
                        ?? defaultCategory;

                    var product = new Product
                    {
                        Name = name,
                        NameArabic = nameArabic ?? "",
                        Description = description ?? "",
                        SKU = sku ?? GenerateSKU(name),
                        Barcode = barcode ?? "",
                        PurchasePrice = purchasePrice,
                        SellingPrice = sellingPrice,
                        StockQuantity = stockQuantity,
                        MinStockLevel = minStockLevel,
                        Unit = unit ?? "قطعة",
                        CategoryId = category.CategoryId,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    if (await _databaseService.AddProductAsync(product))
                    {
                        result.ProductsImported++;
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error importing product at row {row}: {ex.Message}");
                }
            }
        }

        private async Task ImportCustomersAsync(ExcelPackage package, ImportResult result)
        {
            var worksheet = package.Workbook.Worksheets.FirstOrDefault(w => 
                w.Name.Contains("Customer", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("Client", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("عميل", StringComparison.OrdinalIgnoreCase));

            if (worksheet == null) return;

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1) return;

            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var name = worksheet.Cells[row, 1].Text?.Trim();
                    var nameArabic = worksheet.Cells[row, 2].Text?.Trim();
                    var phone = worksheet.Cells[row, 3].Text?.Trim();
                    var email = worksheet.Cells[row, 4].Text?.Trim();
                    var address = worksheet.Cells[row, 5].Text?.Trim();

                    if (string.IsNullOrEmpty(name)) continue;

                    var customer = new Customer
                    {
                        Name = name,
                        NameArabic = nameArabic ?? "",
                        Phone = phone ?? "",
                        Email = email ?? "",
                        Address = address ?? "",
                        AccountBalance = 0,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    if (await _databaseService.AddCustomerAsync(customer))
                    {
                        result.CustomersImported++;
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error importing customer at row {row}: {ex.Message}");
                }
            }
        }

        private async Task ImportSuppliersAsync(ExcelPackage package, ImportResult result)
        {
            var worksheet = package.Workbook.Worksheets.FirstOrDefault(w => 
                w.Name.Contains("Supplier", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("Vendor", StringComparison.OrdinalIgnoreCase) ||
                w.Name.Contains("مورد", StringComparison.OrdinalIgnoreCase));

            if (worksheet == null) return;

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            if (rowCount <= 1) return;

            var databaseService = new DatabaseService();

            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var name = worksheet.Cells[row, 1].Text?.Trim();
                    var nameArabic = worksheet.Cells[row, 2].Text?.Trim();
                    var contactPerson = worksheet.Cells[row, 3].Text?.Trim();
                    var phone = worksheet.Cells[row, 4].Text?.Trim();
                    var email = worksheet.Cells[row, 5].Text?.Trim();
                    var address = worksheet.Cells[row, 6].Text?.Trim();

                    if (string.IsNullOrEmpty(name)) continue;

                    var supplier = new Supplier
                    {
                        Name = name,
                        NameArabic = nameArabic ?? "",
                        ContactPerson = contactPerson ?? "",
                        Phone = phone ?? "",
                        Email = email ?? "",
                        Address = address ?? "",
                        AccountBalance = 0,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };

                    // Add supplier using context directly since DatabaseService doesn't have AddSupplierAsync
                    using var context = new StoreDbContext();
                    context.Suppliers.Add(supplier);
                    await context.SaveChangesAsync();
                    result.SuppliersImported++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error importing supplier at row {row}: {ex.Message}");
                }
            }
        }

        private async Task CreateDefaultCategoriesAsync(ImportResult result)
        {
            var defaultCategories = new List<Category>
            {
                new Category { Name = "General", NameArabic = "عام", Description = "Default category" },
                new Category { Name = "Electronics", NameArabic = "إلكترونيات", Description = "Electronic items" },
                new Category { Name = "Clothing", NameArabic = "ملابس", Description = "Clothing items" },
                new Category { Name = "Food", NameArabic = "طعام", Description = "Food items" },
                new Category { Name = "Books", NameArabic = "كتب", Description = "Books and stationery" }
            };

            foreach (var category in defaultCategories)
            {
                try
                {
                    if (await _databaseService.AddCategoryAsync(category))
                    {
                        result.CategoriesImported++;
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error creating default category {category.Name}: {ex.Message}");
                }
            }
        }

        private string GenerateSKU(string productName)
        {
            var random = new Random();
            var prefix = productName.Length >= 3 ? productName.Substring(0, 3).ToUpper() : "PRD";
            var suffix = random.Next(1000, 9999);
            return $"{prefix}{suffix}";
        }
    }

    public class ImportResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int CategoriesImported { get; set; }
        public int ProductsImported { get; set; }
        public int CustomersImported { get; set; }
        public int SuppliersImported { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}