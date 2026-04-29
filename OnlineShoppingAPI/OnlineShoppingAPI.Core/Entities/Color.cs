using System;
using System.Collections.Generic;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents available colors
    /// </summary>
    public class Color : BaseEntity
    {
        public string ColorName { get; set; }
        public string ColorCode { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public virtual ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();
    }
}
