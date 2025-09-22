using Microsoft.EntityFrameworkCore;
using StoreAccountant.Data;
using StoreAccountant.Models;
using Microsoft.EntityFrameworkCore;

namespace StoreAccountant.Services
{
    public class DatabaseService
    {
        private StoreDbContext _context;

        public DatabaseService(StoreDbContext context)
        {
            _context = context;
            // Ensure database is created on initialization
            try
            {
                _context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
            }
        }

        public DatabaseService() : this(new StoreDbContext())
        {
        }
        
        // Ensure default data exists
        public async Task EnsureDefaultDataAsync()
        {
            try
            {
                // Ensure default cash customer exists
                var defaultCustomer = await _context.Customers.FindAsync(1);
                if (defaultCustomer == null)
                {
                    defaultCustomer = new Customer
                    {
                        CustomerId = 1,
                        Name = "عميل نقدي",
                        Phone = "",
                        Email = "",
                        Address = "",
                        IsActive = true,
                        CreatedDate = DateTime.Now,
                        LastModified = DateTime.Now
                    };
                    _context.Customers.Add(defaultCustomer);
                    await _context.SaveChangesAsync();
                    System.Diagnostics.Debug.WriteLine("Created default cash customer");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error ensuring default data: {ex.Message}");
            }
        }

        // Product Services
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task<Product?> GetProductByBarcodeAsync(string barcode)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);
        }

        public async Task<bool> AddProductAsync(Product product)
        {
            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                product.LastModified = DateTime.Now;
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                var product = await GetProductByIdAsync(productId);
                if (product != null)
                {
                    product.IsActive = false;
                    product.LastModified = DateTime.Now;
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // Category Services
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<bool> AddCategoryAsync(Category category)
        {
            try
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            try
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            try
            {
                var category = await _context.Categories.FindAsync(categoryId);
                if (category != null)
                {
                    category.IsActive = false;
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CategoryHasProductsAsync(int categoryId)
        {
            try
            {
                return await _context.Products
                    .AnyAsync(p => p.CategoryId == categoryId && p.IsActive);
            }
            catch
            {
                return false;
            }
        }

        // Customer Services
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task<bool> AddCustomerAsync(Customer customer)
        {
            try
            {
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            try
            {
                customer.LastModified = DateTime.Now;
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Sale Services
        public async Task<bool> AddSaleAsync(Sale sale)
        {
            // Use a fresh context for this operation to avoid tracking issues
            using var context = new StoreDbContext();
            
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Starting AddSaleAsync ===");
                
                // Ensure database and directory exist
                var dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(dataDirectory))
                {
                    Directory.CreateDirectory(dataDirectory);
                    System.Diagnostics.Debug.WriteLine($"Created data directory: {dataDirectory}");
                }
                
                // Ensure database is initialized
                await context.Database.EnsureCreatedAsync();
                System.Diagnostics.Debug.WriteLine("Database ensured created");
                
                // Test database connection
                if (!await context.Database.CanConnectAsync())
                {
                    System.Diagnostics.Debug.WriteLine("Cannot connect to database");
                    return false;
                }
                
                // Validate sale items
                if (sale.SaleItems == null || !sale.SaleItems.Any())
                {
                    System.Diagnostics.Debug.WriteLine("No sale items provided");
                    return false;
                }
                
                using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    // Validate Customer exists or create default
                    var customerId = sale.CustomerId ?? 1;
                    var customer = await context.Customers.FindAsync(customerId);
                    if (customer == null)
                    {
                        // Create default cash customer if not exists
                        customer = new Customer
                        {
                            CustomerId = 1,
                            Name = "عميل نقدي",
                            Phone = "",
                            Email = "",
                            Address = "",
                            IsActive = true,
                            CreatedDate = DateTime.Now,
                            LastModified = DateTime.Now
                        };
                        context.Customers.Add(customer);
                        await context.SaveChangesAsync();
                        customerId = customer.CustomerId;
                        System.Diagnostics.Debug.WriteLine($"Created default customer with ID: {customerId}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Using existing customer: {customer.Name} (ID: {customerId})");
                    }
                    
                    // Generate invoice number
                    var lastInvoice = await context.Sales
                        .OrderByDescending(s => s.SaleId)
                        .FirstOrDefaultAsync();
                    
                    var invoiceNumber = $"INV{DateTime.Now:yyyyMM}{(lastInvoice?.SaleId + 1 ?? 1):D4}";
                    
                    System.Diagnostics.Debug.WriteLine($"Generated invoice number: {invoiceNumber}");
                    System.Diagnostics.Debug.WriteLine($"Sale items count: {sale.SaleItems.Count}");

                    // Validate all products exist and have sufficient stock before starting transaction
                    foreach (var item in sale.SaleItems)
                    {
                        var product = await context.Products.FindAsync(item.ProductId);
                        if (product == null)
                        {
                            throw new InvalidOperationException($"المنتج غير موجود: ProductId={item.ProductId}. يرجى التأكد من وجود هذا المنتج في قاعدة البيانات.");
                        }
                        
                        if (product.StockQuantity < item.Quantity)
                        {
                            throw new InvalidOperationException($"المخزون غير كافي للمنتج {product.Name}. المتوفر: {product.StockQuantity}, المطلوب: {item.Quantity}");
                        }
                        System.Diagnostics.Debug.WriteLine($"Validated product {product.Name}: {product.StockQuantity} available, {item.Quantity} requested");
                    }

                    // Create a clean sale entity without tracking issues
                    var cleanSale = new Sale
                    {
                        CustomerId = customerId, // Use validated customer ID
                        SaleDate = sale.SaleDate,
                        SubTotal = sale.SubTotal,
                        DiscountAmount = sale.DiscountAmount,
                        TotalAmount = sale.TotalAmount,
                        PaidAmount = sale.PaidAmount,
                        RemainingAmount = sale.RemainingAmount,
                        Status = sale.Status,
                        PaymentMethod = sale.PaymentMethod,
                        Notes = sale.Notes,
                        InvoiceNumber = invoiceNumber,
                        CreatedDate = DateTime.Now,
                        LastModified = DateTime.Now,
                        SaleItems = new List<SaleItem>()
                    };

                    // Create clean sale items with validated product IDs
                    foreach (var item in sale.SaleItems)
                    {
                        var cleanItem = new SaleItem
                        {
                            ProductId = item.ProductId, // Already validated above
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            DiscountAmount = item.DiscountAmount,
                            TotalAmount = item.TotalAmount
                        };
                        cleanSale.SaleItems.Add(cleanItem);
                        System.Diagnostics.Debug.WriteLine($"Added clean sale item: ProductId={cleanItem.ProductId}, Quantity={cleanItem.Quantity}");
                    }

                    // Add and save the sale
                    context.Sales.Add(cleanSale);
                    await context.SaveChangesAsync();
                    System.Diagnostics.Debug.WriteLine($"Sale saved with ID: {cleanSale.SaleId}");

                    // Update inventory for each sale item
                    foreach (var item in cleanSale.SaleItems)
                    {
                        var product = await context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            var previousStock = product.StockQuantity;
                            product.StockQuantity -= item.Quantity;
                            product.LastModified = DateTime.Now;
                            
                            System.Diagnostics.Debug.WriteLine($"Updated product {product.Name}: stock {previousStock} -> {product.StockQuantity}");

                            // Add inventory transaction
                            var inventoryTransaction = new InventoryTransaction
                            {
                                ProductId = item.ProductId,
                                Type = TransactionType.Out,
                                Quantity = item.Quantity,
                                PreviousStock = previousStock,
                                NewStock = product.StockQuantity,
                                Reference = $"Sale-{cleanSale.InvoiceNumber}",
                                Notes = $"Sale to {customer.Name}",
                                TransactionDate = DateTime.Now
                            };
                            context.InventoryTransactions.Add(inventoryTransaction);
                        }
                    }

                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    System.Diagnostics.Debug.WriteLine("Transaction committed successfully");
                    
                    // Copy the generated ID back to the original sale
                    sale.SaleId = cleanSale.SaleId;
                    sale.InvoiceNumber = cleanSale.InvoiceNumber;
                    
                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    System.Diagnostics.Debug.WriteLine($"Transaction rolled back: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    
                    // Handle specific SQLite foreign key constraint errors
                    if (ex.Message.Contains("FOREIGN KEY constraint failed") || ex.InnerException?.Message.Contains("FOREIGN KEY constraint failed") == true)
                    {
                        throw new InvalidOperationException($"خطأ في مرجع قاعدة البيانات: هناك مشكلة في ربط البيانات.\n\nالحلول المقترحة:\n• تأكد من وجود العميل في قاعدة البيانات\n• تأكد من وجود جميع المنتجات\n• أعد تحميل البيانات الأساسية", ex);
                    }
                    
                    // Re-throw specific errors to be handled in the UI
                    if (ex.Message.Contains("المخزون غير كافي") || ex.Message.Contains("المنتج غير موجود"))
                    {
                        throw;
                    }
                    
                    throw new InvalidOperationException($"حدث خطأ أثناء حفظ الفاتورة: {ex.Message}\n\nتفاصيل إضافية: {ex.InnerException?.Message}", ex);
                }
            }
            catch (InvalidOperationException)
            {
                // Re-throw our custom exceptions
                throw;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in AddSaleAsync: {ex.GetType().Name} - {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw new InvalidOperationException($"حدث خطأ غير متوقع أثناء حفظ الفاتورة: {ex.Message}\n\nتفاصيل إضافية: {ex.InnerException?.Message}", ex);
            }
        }

        public async Task<List<Sale>> GetRecentSalesAsync(int days = 30)
        {
            var fromDate = DateTime.Now.AddDays(-days);
            return await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .Where(s => s.SaleDate >= fromDate)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<List<Sale>> GetSalesByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .Where(s => s.SaleDate >= fromDate && s.SaleDate <= toDate)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        // Inventory Services
        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.StockQuantity <= p.MinStockLevel)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();
        }

        public async Task<bool> AdjustInventoryAsync(int productId, int newQuantity, string notes)
        {
            try
            {
                var product = await GetProductByIdAsync(productId);
                if (product != null)
                {
                    var previousStock = product.StockQuantity;
                    product.StockQuantity = newQuantity;
                    product.LastModified = DateTime.Now;

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = productId,
                        Type = TransactionType.Adjustment,
                        Quantity = Math.Abs(newQuantity - previousStock),
                        PreviousStock = previousStock,
                        NewStock = newQuantity,
                        Reference = "Manual Adjustment",
                        Notes = notes
                    };

                    _context.InventoryTransactions.Add(inventoryTransaction);
                    _context.Products.Update(product);
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // Dashboard Services
        public async Task<Dictionary<string, object>> GetDashboardDataAsync()
        {
            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            // Fix SQLite decimal sum issue by using ToListAsync first
            var todaySalesData = await _context.Sales
                .Where(s => s.SaleDate.Date == today && s.Status == SaleStatus.Completed)
                .ToListAsync();
            var todaySales = todaySalesData.Sum(s => s.TotalAmount);

            var monthSalesData = await _context.Sales
                .Where(s => s.SaleDate >= thisMonth && s.Status == SaleStatus.Completed)
                .ToListAsync();
            var monthSales = monthSalesData.Sum(s => s.TotalAmount);

            var totalProducts = await _context.Products
                .Where(p => p.IsActive)
                .CountAsync();

            var lowStockCount = await _context.Products
                .Where(p => p.IsActive && p.StockQuantity <= p.MinStockLevel)
                .CountAsync();

            var totalCustomers = await _context.Customers
                .Where(c => c.IsActive)
                .CountAsync();

            return new Dictionary<string, object>
            {
                ["TodaySales"] = todaySales,
                ["MonthSales"] = monthSales,
                ["TotalProducts"] = totalProducts,
                ["LowStockCount"] = lowStockCount,
                ["TotalCustomers"] = totalCustomers
            };
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}