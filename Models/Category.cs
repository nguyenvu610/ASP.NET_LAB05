using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab04.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Không được để trống")]
        public string Name { get; set; }

        public List<Product> Products { get; set; }
    }
}
