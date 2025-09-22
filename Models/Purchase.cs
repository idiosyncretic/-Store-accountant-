using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreAccountant.Models
{
    public enum PurchaseStatus
    {
        Pending = 0,
        Received = 1,
        Cancelled = 2
    }

    public class Purchase
    {
        [Key]
        public int PurchaseId { get; set; }
        
        [StringLength(50)]
        public string PurchaseNumber { get; set; } = string.Empty;
        
        public int SupplierId { get; set; }
        
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; } = 0;
        
        public PurchaseStatus Status { get; set; } = PurchaseStatus.Pending;
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastModified { get; set; }
        
        // Navigation properties
        public Supplier Supplier { get; set; }
        public ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
    }
}
