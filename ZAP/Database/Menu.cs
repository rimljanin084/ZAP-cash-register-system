namespace ZAP.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Menu")]
    public partial class Menu
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Menu()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        [Key]
        public int menuItemID { get; set; }

        [Required]
        [StringLength(100)]
        public string dishName { get; set; }

        public decimal price { get; set; }

        [Required]
        [StringLength(20)]
        public string menuCategory { get; set; }

        [StringLength(255)]
        public string imagePath { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItems> OrderItems { get; set; }
    }
}
