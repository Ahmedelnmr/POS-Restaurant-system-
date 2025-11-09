using System.ComponentModel.DataAnnotations;

namespace Restaurant_POS.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal SubTotal { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Tax { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal Discount { get; set; } = 0;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        public bool Printed { get; set; } = false;

        // Navigation Properties
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

