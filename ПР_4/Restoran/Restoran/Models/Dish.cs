using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran.Models
{
    public class Dish
    {
        [Key]
        [Column("Id_dish", Order = 0)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(Order = 1)]
        public string Name { get; set; }

        [MaxLength(255)]
        [Column(Order = 2)]
        public string Description { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(Order = 3)]
        public string Category { get; set; } 

        [Column("Cost", TypeName = "decimal(18, 2)", Order = 4)]
        public decimal Price { get; set; }
        public List<OrderItem> Orders { get; set; } = new List<OrderItem>();
    }
}
