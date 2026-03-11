using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Models.Entities
{
    public class Product
    {
        [Key]
        public int Pid { get; set; }

        [Required]
        public string Name { get; set; }
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        

    }
}
