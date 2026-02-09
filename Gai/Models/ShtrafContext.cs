using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Gai.Models;

public partial class ShtrafContext : DbContext
{
    public ShtrafContext()
    {
    }

    public ShtrafContext(DbContextOptions<ShtrafContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Fine> Fines { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PoliceOfficer> PoliceOfficers { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-HSO8LHG\\SQLEXPRESS;Database=shtraf;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Article__3213E83F46E8898C");

            entity.ToTable("Article");

            entity.HasIndex(e => e.НомерСтатьи, "UQ__Article__C8A5F277DAB61EDE").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.МинимальнаяСуммаШтрафа)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Минимальная_сумма_штрафа");
            entity.Property(e => e.НомерСтатьи)
                .HasMaxLength(10)
                .HasColumnName("Номер_статьи");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Driver__3213E83FC167B9A1");

            entity.ToTable("Driver");

            entity.HasIndex(e => e.НомерВодительскогоУдостоверения, "UQ__Driver__BF790C78C31DF3F5").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Адрес)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ДатаВыдачиПрав)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ДатаОкончанияПрав)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ДатаРождения)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.КатегорииПрав)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.НомерВодительскогоУдостоверения)
                .HasMaxLength(20)
                .HasColumnName("Номер_водительского_удостоверения");
            entity.Property(e => e.Статус)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Телефон)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Фио)
                .HasMaxLength(100)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<Fine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Fine__3213E83FF37C7FD7");

            entity.ToTable("Fine");

            entity.HasIndex(e => e.Уин, "UQ__Fine__A9B34C7ED31A5DAE").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdВодителя).HasColumnName("ID_водителя");
            entity.Property(e => e.IdСотрудника).HasColumnName("ID_сотрудника");
            entity.Property(e => e.IdСтатьи).HasColumnName("ID_статьи");
            entity.Property(e => e.IdТранспортногоСредства).HasColumnName("ID_транспортного_средства");
            entity.Property(e => e.ДатаНарушения).HasColumnName("Дата_нарушения");
            entity.Property(e => e.СтатусОплаты)
                .HasMaxLength(20)
                .HasDefaultValue("не оплачен")
                .HasColumnName("Статус_оплаты");
            entity.Property(e => e.Уин)
                .HasMaxLength(50)
                .HasColumnName("УИН");
            entity.Property(e => e.СуммаШтрафа)
            .HasColumnType("decimal(10, 2)")
            .HasColumnName("Сумма_штрафа");


            entity.HasOne(d => d.IdВодителяNavigation).WithMany(p => p.Fines)
                .HasForeignKey(d => d.IdВодителя)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Fine__ID_водител__34C8D9D1");

            entity.HasOne(d => d.IdСотрудникаNavigation).WithMany(p => p.Fines)
                .HasForeignKey(d => d.IdСотрудника)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Fine__ID_сотрудн__36B12243");

            entity.HasOne(d => d.IdСтатьиNavigation).WithMany(p => p.Fines)
                .HasForeignKey(d => d.IdСтатьи)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Fine__ID_статьи__37A5467C");

            entity.HasOne(d => d.IdТранспортногоСредстваNavigation).WithMany(p => p.Fines)
                .HasForeignKey(d => d.IdТранспортногоСредства)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Fine__ID_транспо__35BCFE0A");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payment__3213E83F9A556E18");

            entity.ToTable("Payment");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdШтрафа).HasColumnName("ID_штрафа");
            entity.Property(e => e.ДатаПлатежа).HasColumnName("Дата_платежа");

            entity.HasOne(d => d.IdШтрафаNavigation).WithMany(p => p.Payments)
                .HasForeignKey(d => d.IdШтрафа)
                .HasConstraintName("FK__Payment__ID_штра__3A81B327");
        });

        modelBuilder.Entity<PoliceOfficer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PoliceOf__3213E83F7C1C9D97");

            entity.ToTable("PoliceOfficer");

            entity.HasIndex(e => e.НомерЖетона, "UQ__PoliceOf__00CFAA33C381A4A9").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.НомерЖетона)
                .HasMaxLength(20)
                .HasColumnName("Номер_жетона");
            entity.Property(e => e.Фио)
                .HasMaxLength(100)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Vehicle__3213E83F40691B02");

            entity.ToTable("Vehicle");

            entity.HasIndex(e => e.ГосударственныйНомер, "UQ__Vehicle__5C70EAA04E42009A").IsUnique();

            entity.HasIndex(e => e.Vin, "UQ__Vehicle__C5DF234C714870AC").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdВладельца).HasColumnName("ID_владельца");
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .HasColumnName("VIN");
            entity.Property(e => e.ГосударственныйНомер)
                .HasMaxLength(15)
                .HasColumnName("Государственный_номер");

            entity.HasOne(d => d.IdВладельцаNavigation).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.IdВладельца)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vehicle__ID_влад__29572725");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
