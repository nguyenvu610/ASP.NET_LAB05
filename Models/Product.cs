using System.ComponentModel.DataAnnotations;

namespace Lab04.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Không được để trống")]
        public string Name { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Phải chọn danh mục")]
        public int CategoryId { get; set; }

        public Category Category { get; set; }
    }
}
