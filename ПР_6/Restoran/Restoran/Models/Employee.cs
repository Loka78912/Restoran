using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran.Models
{
    public class Employee
    {
        [Key]
        [Column("Id_employee", Order = 0)] 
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

        [Required]
        [MaxLength(50)]
        [Column(Order = 4)]
        public string Post { get; set; } 

        [Required]
        [MaxLength(20)]
        [Column(Order = 5)]
        public string Number { get; set; } 
        public List<Category> Visitors { get; set; } = new List<Category>();
    }
}
