using System.ComponentModel.DataAnnotations;

namespace InvoiceBlazorApp.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string? OrderId { get; set; }
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public List<OrderDetail> OrderDetails { get; set; } = new();


    }
}
