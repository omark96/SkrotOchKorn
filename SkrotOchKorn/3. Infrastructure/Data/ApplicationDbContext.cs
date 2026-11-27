using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<EmploymentType> EmploymentTypes { get; set; }
        public DbSet<Title> Titles { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Machine> Machines { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<PayrollDetail> PayrollDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Employee>()
                .HasOne(e => e.PayrollDetail)
                .WithOne(pd => pd.Employee)
                .HasForeignKey<PayrollDetail>(pd => pd.EmployeeId);

            builder.Entity<Machine>().Property(m => m.PricePerHour).HasColumnType(SqlDbType.Money.ToString());
            builder.Entity<Booking>().Property(b => b.BookedPricePerHour).HasColumnType(SqlDbType.Money.ToString());
            builder.Entity<PayrollDetail>().Property(pd => pd.Salary).HasColumnType(SqlDbType.Money.ToString());
            builder.Entity<PayrollDetail>().Property(pd => pd.TaxRate).HasPrecision(5, 4);
            builder.Entity<ApplicationUser>().HasOne(au => au.Customer).WithOne().HasForeignKey<Customer>(c => c.UserId);
            builder.Entity<ApplicationUser>().HasOne(au => au.Employee).WithOne().HasForeignKey<Employee>(e => e.UserId);

            builder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
