using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Shop.Data.Models
{
    public class User : IdentityUser<int>
    {
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public virtual ICollection<SearchQuery> SearchQueries { get; set; } = new List<SearchQuery>();
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual Cart? Cart { get; set; }
    }
}