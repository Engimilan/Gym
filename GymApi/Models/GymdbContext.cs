using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Models;

public partial class GymdbContext : DbContext
{
    public GymdbContext()
    {
    }

    public GymdbContext(DbContextOptions<GymdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lessons");

            entity.Property(e => e.DurationMinutes).HasColumnType("int(11)");
            entity.Property(e => e.Level).HasColumnType("int(11)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime");
            entity.Property(e => e.Trainer).HasMaxLength(50);

            entity.HasMany(d => d.Members).WithMany(p => p.Lessons)
                .UsingEntity<Dictionary<string, object>>(
                    "Lessonmember",
                    r => r.HasOne<Member>().WithMany()
                        .HasForeignKey("MemberId")
                        .HasConstraintName("lessonmembers_ibfk_2"),
                    l => l.HasOne<Lesson>().WithMany()
                        .HasForeignKey("LessonId")
                        .HasConstraintName("lessonmembers_ibfk_1"),
                    j =>
                    {
                        j.HasKey("LessonId", "MemberId").HasName("PRIMARY");
                        j.ToTable("lessonmembers");
                        j.HasIndex(new[] { "MemberId" }, "MemberId");
                    });
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("members");

            entity.Property(e => e.BirthYear).HasColumnType("int(11)");
            entity.Property(e => e.City).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
