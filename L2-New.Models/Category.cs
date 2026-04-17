using System.ComponentModel.DataAnnotations;

namespace L2_New.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
