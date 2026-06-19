using System.ComponentModel.DataAnnotations;

namespace Talabat.Core.DTOs.Basket
{
    public class BasketItemsDto
    {
        [Required]
        public int Id { get; set; }      
        [Required]
        public string Name { get; set; }       
        [Required]
        public string PictureUrl { get; set; }       
        [Required]
        public string Brand { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        [Range(0.1, double.MaxValue, ErrorMessage = "Price must be greater than Zero!!")]
        public decimal Price { get; set; }
        [Required]
        [Range(1,int.MaxValue,ErrorMessage = "Quantity must be at least One item!!")]
        public int Quantity { get; set; }
    }
}