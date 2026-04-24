using System.ComponentModel.DataAnnotations;

namespace commerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        public int CategoryId { get; set; }

        public int SellerId { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string Description { get; set; }

        public string ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int? MaxPurchaseLimit { get; set; }
    }
}
