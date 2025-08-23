using System.ComponentModel.DataAnnotations.Schema;

namespace AliBaba_Academy.Models
{
    public class Trainee
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string Address { get; set; } = null!;
        public int DepId { get; set; }

        [ForeignKey("DepId")]
        [InverseProperty("Trainees")]
        public virtual Department Department { get; set; } = new Department();

        [InverseProperty("Trainee")]
        public virtual ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
    }
}
