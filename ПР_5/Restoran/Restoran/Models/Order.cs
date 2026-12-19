using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; } 
        [Column("Id_visitor", Order = 0)]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Visitor { get; set; }

        [Column("Id_dish", Order = 1)]
        public int DishId { get; set; }

        [ForeignKey("DishId")]
        public virtual Dish Dish { get; set; }

        [Column(Order = 2)]
        public int Quantity { get; set; }
    }
}
