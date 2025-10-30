using System.ComponentModel.DataAnnotations;

namespace CategoriesSite.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        [Required]
        public string ProductName { get; set; }
        public int IDCategory { get; set; }
    }
}
