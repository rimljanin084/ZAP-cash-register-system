namespace ZAP.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Consoles
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Consoles()
        {
            OrderItems = new HashSet<OrderItems>();
        }

        [Key]
        public int consoleID { get; set; }

        [Required]
        [StringLength(100)]
        public string modelName { get; set; }

        public decimal pricePerHour { get; set; }

        [StringLength(255)]
        public string imagePath { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItems> OrderItems { get; set; }
    }
}
