using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceBlazorApp.Models
{
    public class OrderDetail
    {
        [Key]
        public int Id { get; set; }
        public string? ItemName { get; set; }
        public decimal Price { get; set; }
        public int Qty { get; set; }
        [NotMapped]
        public decimal Total => (decimal)(Price * Qty);


    }
}
