using System.ComponentModel.DataAnnotations;

namespace BookStore.DAL.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string AuthorFullName { get; set; }

        public string Publisher { get; set; }

        public int Pages { get; set; }

        public string Genre { get; set; }

        public int Year { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SalePrice { get; set; }

        public int Quantity { get; set; }

        public int SoldCount { get; set; }

        public int? PreviousBookId { get; set; }

        public bool IsOnSale { get; set; }

        public double Discount { get; set; }
    }
}
