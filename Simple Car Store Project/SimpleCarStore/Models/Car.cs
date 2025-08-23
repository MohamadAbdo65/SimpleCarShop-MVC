using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleCarStore.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string City { get; set; } = null!;
        public float price { get; set; }
        public int BrandId { get; set; }
        public float KMAmount { get; set; }
        public string Color { get; set; } = null!;
        public string? ImageUrl { get; set; } = null!;
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        [InverseProperty("Cars")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("BrandId")]
        [InverseProperty("Cars")]
        public virtual Brand Brand { get; set; } = null!;
    }
}
