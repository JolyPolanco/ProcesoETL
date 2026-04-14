using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using proceso_etl.Entities.Dwh.dim;
using proceso_etl.Entities.Dwh.fact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETL.Infraestructure.Contexts
{
    public partial class AnalyticDbContext: DbContext
    {
        public AnalyticDbContext(DbContextOptions<AnalyticDbContext> options): base(options) 
        {
            
        }

        public virtual DbSet<Customer> Customers { get; set; }

        public virtual DbSet<Location> Locations { get; set; }

        public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<Sale> Sales { get; set; }

        public virtual DbSet<Time> Times { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new proceso_etl.Infraestructure.Configurations.Dwh.CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new proceso_etl.Infraestructure.Configurations.Dwh.LocationConfiguration());
            modelBuilder.ApplyConfiguration(new proceso_etl.Infraestructure.Configurations.Dwh.OrderStatusConfiguration());
            modelBuilder.ApplyConfiguration(new proceso_etl.Infraestructure.Configurations.Dwh.ProductConfiguration());
            modelBuilder.ApplyConfiguration(new proceso_etl.Infraestructure.Configurations.Dwh.SaleConfiguration());
            modelBuilder.ApplyConfiguration(new proceso_etl.Infraestructure.Configurations.Dwh.TimeConfiguration());

            OnModelCreatingPartial(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=SalesDW;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            }
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }

}

