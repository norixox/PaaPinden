using PåPinden.Components.Data;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;

namespace PåPinden.Components.Models
{
    public class Post
    {
        public Guid PostId { get; set; } = Guid.NewGuid();
        public string Caption { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string OwnerId { get; set; } = string.Empty;
        public ApplicationUser? Owner { get; set; }
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
        public string Yarn { get; set; } = string.Empty;
        public string NeedleSize { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
    }
}
