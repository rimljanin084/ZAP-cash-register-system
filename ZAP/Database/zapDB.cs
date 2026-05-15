using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ZAP.Database
{
    public partial class zapDB : DbContext
    {
        public zapDB()
            : base("name=zapDB")
        {
        }

        public virtual DbSet<Clients> Clients { get; set; }
        public virtual DbSet<Consoles> Consoles { get; set; }
        public virtual DbSet<Menu> Menu { get; set; }
        public virtual DbSet<OrderItems> OrderItems { get; set; }
        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<Payments> Payments { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Consoles>()
                .Property(e => e.pricePerHour)
                .HasPrecision(8, 2);

            modelBuilder.Entity<Menu>()
                .Property(e => e.price)
                .HasPrecision(8, 2);

            modelBuilder.Entity<Payments>()
                .Property(e => e.paymentSum)
                .HasPrecision(8, 2);

            modelBuilder.Entity<Users>()
                .Property(e => e.passwordHash)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
