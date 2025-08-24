using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class Book
    {
        //public int Id { get; set; }

        //[Required]
        //public string Title { get; set; }

        //[MaxLength(length:100)]
        //public string Description { get; set; }
        //public string Language { get; set; }

        //[Required, MaxLength(length:13)]
        //public string ISBN { get; set; }  // Identity book number

        //[Required, DataType(DataType.Date), Display(Name = "Data Published")]
        //public DateTime DatePublished { get; set; }

        //[Required, DataType(DataType.Currency)]
        //public int Price { get; set; }

        //[Required]
        //public string Author { get; set; }

        //[Display(Name = "Image URL")]
        //public string ImageUrl { get; set; }

        public int Id { get; set; }
        public required string Title { get; set; }

        [MaxLength(length: 100)]
        public string? Description { get; set; }
        public required string Language { get; set; }

        [MaxLength(length: 13)]
        public required string ISBN { get; set; }  // Identity book number

        [DataType(DataType.Date), Display(Name = "Data Published")]
        public DateTime DatePublished { get; set; }

        [Required, DataType(DataType.Currency)]
        public int Price { get; set; }

        public required string Author { get; set; }

        [Display(Name = "Image URL")]
        public required string ImageUrl { get; set; }
    }
}
