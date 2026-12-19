using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran.Models
{
    public class Category 
    {
        [Key]
        [Column("Id_visitor", Order = 0 )]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(Order = 1)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(Order = 2)]
        public string LastName { get; set; }

        [MaxLength(50)]
        [Column(Order = 3)]
        public string Patronymic { get; set; }

        [Column(Order = 4)]
        public int TableNumber { get; set; }

        [Column(Order = 5)]
        public DateTime DateTime { get; set; } = DateTime.Now;

        [Column("Id_employee", Order = 6)]
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
        public List<OrderItem> Orders { get; set; } = new List<OrderItem>();
    }
}
