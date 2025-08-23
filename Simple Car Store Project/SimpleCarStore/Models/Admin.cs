using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleCarStore.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PermissionLevel { get; set; } // 0: No access, 1: Read-only, 2: Read and Write, 3: Full access

        [ForeignKey("UserId")]
        [InverseProperty("Admin")]
        public virtual User User { get; set; } = null!;

        [InverseProperty("Admin")]
        public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}
