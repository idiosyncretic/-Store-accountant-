using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreAccountant.Models
{
    public enum SaleStatus
    {
        Pending = 0,
        Completed = 1,
        Cancelled = 2,
        Returned = 3
    }

    public enum PaymentMethod
    {
        Cash = 0,
        Card = 1,
        Credit = 2,
        BankTransfer = 3
    }

    public class Sale
    {
        [Key]
        public int SaleId { get; set; }
        
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;
        
        public int? CustomerId { get; set; }
        
        public DateTime SaleDate { get; set; } = DateTime.Now;
        
        [StringLength(20)]
        public string SaleNumber { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingAmount { get; set; } = 0;
        
        public SaleStatus Status { get; set; } = SaleStatus.Pending;
        
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastModified { get; set; }
        
        // Navigation properties
        public Customer? Customer { get; set; }
        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}