using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Models.Entities.DTOs
{
    public class ProductDto
    {
        public int Pid { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
