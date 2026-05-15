namespace ZAP.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Payments
    {
        [Key]
        public int paymentID { get; set; }

        public int orderID { get; set; }

        public DateTime paymentDate { get; set; }

        public decimal paymentSum { get; set; }

        [Required]
        [StringLength(20)]
        public string paymentMethod { get; set; }

        public virtual Orders Orders { get; set; }
    }
}
