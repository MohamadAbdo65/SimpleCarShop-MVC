using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleCarStore.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? IconURL { get; set; } = null!;

        [InverseProperty("Brand")]
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
