using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleCarStore.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string City { get; set; } = null!;

        [InverseProperty("User")]
        public virtual ICollection<Car>? Cars { get; set; } = new List<Car>();

        [InverseProperty("User")]
        public virtual Admin? Admin { get; set; } = null!;
    }
}
