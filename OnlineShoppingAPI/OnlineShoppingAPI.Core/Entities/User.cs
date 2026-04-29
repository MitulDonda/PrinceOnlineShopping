using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents an application user
    /// </summary>
    public class User : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    }
}
