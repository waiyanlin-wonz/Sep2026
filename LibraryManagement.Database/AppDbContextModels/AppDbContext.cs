using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Database.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Borrower> Borrowers { get; set; }

    public virtual DbSet<Borrowing> Borrowings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=Sep2026Db;User ID=sa;Password=sasa@123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId).HasName("PK__Book__3DE0C2075F28D054");

            entity.ToTable("Book");

            entity.HasIndex(e => e.BookNo, "UQ__Book__3DE0BAA904E28DD0").IsUnique();

            entity.Property(e => e.Author).HasMaxLength(150);
            entity.Property(e => e.BookNo).HasMaxLength(50);
            entity.Property(e => e.BookTitle).HasMaxLength(200);
        });

        modelBuilder.Entity<Borrower>(entity =>
        {
            entity.HasKey(e => e.BorrowerId).HasName("PK__Borrower__568EDB57EF6D0088");

            entity.ToTable("Borrower");

            entity.HasIndex(e => e.No, "UQ__Borrower__3214D4A91D99CDB4").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.No).HasMaxLength(50);
        });

        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.HasKey(e => e.BorrowingId).HasName("PK__Borrowin__6CD933D7E00942D5");

            entity.ToTable("Borrowing");

            entity.Property(e => e.BookNo).HasMaxLength(50);
            entity.Property(e => e.BorrowDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.BorrowerNo).HasMaxLength(50);

            entity.HasOne(d => d.BookNoNavigation).WithMany(p => p.Borrowings)
                .HasPrincipalKey(p => p.BookNo)
                .HasForeignKey(d => d.BookNo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowing_Book");

            entity.HasOne(d => d.BorrowerNoNavigation).WithMany(p => p.Borrowings)
                .HasPrincipalKey(p => p.No)
                .HasForeignKey(d => d.BorrowerNo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowing_Borrower");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
