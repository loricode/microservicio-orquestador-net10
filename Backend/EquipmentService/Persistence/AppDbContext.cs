using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<EquipmentEntity> Equipment { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Nombre de la tabla
            modelBuilder.Entity<EquipmentEntity>()
                .ToTable("tbl_equipments");

        }

    }
}
