namespace ZAP.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class OrderItems
    {
        [Key]
        public int orderItemID { get; set; }

        public int orderID { get; set; }

        public int? menuItemID { get; set; }

        public int? consoleID { get; set; }

        public int? goodsCount { get; set; }

        public int? hours { get; set; }

        public virtual Consoles Consoles { get; set; }

        public virtual Menu Menu { get; set; }

        public virtual Orders Orders { get; set; }
    }
}
