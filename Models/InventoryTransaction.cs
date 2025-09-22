using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreAccountant.Models
{
    public enum TransactionType
    {
        In = 0,     // Stock increase
        Out = 1,    // Stock decrease
        Adjustment = 2
    }

    public class InventoryTransaction
    {
        [Key]
        public int TransactionId { get; set; }
        
        public int ProductId { get; set; }
        
        public TransactionType Type { get; set; }
        
        public int Quantity { get; set; }
        
        public int PreviousStock { get; set; }
        
        public int NewStock { get; set; }
        
        [StringLength(200)]
        public string Reference { get; set; } = string.Empty; // Sale ID, Purchase ID, etc.
        
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public Product Product { get; set; }
    }
}