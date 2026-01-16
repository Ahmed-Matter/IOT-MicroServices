using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Sensor.DataAccess.Models;

namespace Sensor.DataAccess.DBContexts;

public partial class SensorDBcontext : DbContext
{
    public SensorDBcontext()
    {
    }

    public SensorDBcontext(DbContextOptions<SensorDBcontext> options)
        : base(options)
    {
    }

    public virtual DbSet<TimeSeries> TimeSeries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=PIVOT\\SQLEXPRESS;Database=SensorDB;User Id=sa; password=Piv0t#; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TimeSeries>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Pk_sensorData");

            entity.ToTable("timeSeries");

            entity.HasIndex(e => new { e.SensorId, e.RecTime }, "UQ__timeSeri__5F2B33C7FC11E4AB").IsUnique();

            entity.Property(e => e.ReceivedAt).HasColumnName("received_at");
            entity.Property(e => e.SensorId).HasMaxLength(50);
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("unit");
            entity.Property(e => e.Value)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("value");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
