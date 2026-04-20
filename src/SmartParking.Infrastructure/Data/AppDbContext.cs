using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ParkingLocation> ParkingLocations => Set<ParkingLocation>();
    public DbSet<ParkingSlot> ParkingSlots => Set<ParkingSlot>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<EntryExitLog> EntryExitLogs => Set<EntryExitLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(x => x.RoleId);
            entity.Property(x => x.RoleName).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(200);
            entity.HasIndex(x => x.RoleName).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.PhoneNumber).IsUnique();
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.HasOne(x => x.Role)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ParkingLocation>(entity =>
        {
            entity.HasKey(x => x.LocationId);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(200).IsRequired();
            entity.Property(x => x.City).HasMaxLength(80).IsRequired();
            entity.Property(x => x.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ParkingSlot>(entity =>
        {
            entity.HasKey(x => x.SlotId);
            entity.Property(x => x.SlotNumber).HasMaxLength(30).IsRequired();
            entity.Property(x => x.VehicleType).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.HasIndex(x => new { x.LocationId, x.SlotNumber }).IsUnique();
            entity.HasOne(x => x.Location)
                .WithMany(x => x.ParkingSlots)
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TimeSlot>(entity =>
        {
            entity.HasKey(x => x.TimeSlotId);
            entity.Property(x => x.Name).HasMaxLength(60).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            AddCheckConstraint(entity, "CK_TimeSlots_EndTimeAfterStartTime", "[EndTime] > [StartTime]");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(x => x.BookingId);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.ReferenceCode).HasMaxLength(40).IsRequired();
            entity.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            entity.HasIndex(x => x.ReferenceCode).IsUnique();
            entity.HasIndex(x => new { x.SlotId, x.BookingDate, x.TimeSlotId }).IsUnique();
            AddCheckConstraint(entity, "CK_Bookings_TotalAmount_NonNegative", "[TotalAmount] >= 0");
            entity.HasOne(x => x.User)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Slot)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.SlotId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TimeSlot)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(x => x.PaymentId);
            entity.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            entity.Property(x => x.PaymentStatus).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.Provider).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(10).IsRequired();
            entity.Property(x => x.TransactionReference).HasMaxLength(100);
            entity.Property(x => x.Provider).HasDefaultValue("Manual");
            entity.Property(x => x.Currency).HasDefaultValue("USD");
            AddCheckConstraint(entity, "CK_Payments_Amount_Positive", "[Amount] > 0");
            entity.HasOne(x => x.Booking)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EntryExitLog>(entity =>
        {
            entity.HasKey(x => x.LogId);
            entity.Property(x => x.DurationHours).HasColumnType("decimal(18,2)");
            entity.Property(x => x.ExtraCharges).HasColumnType("decimal(18,2)");
            AddCheckConstraint(entity, "CK_EntryExitLogs_DurationHours_NonNegative", "[DurationHours] >= 0");
            AddCheckConstraint(entity, "CK_EntryExitLogs_ExtraCharges_NonNegative", "[ExtraCharges] >= 0");
            entity.HasOne(x => x.Booking)
                .WithOne(x => x.EntryExitLog)
                .HasForeignKey<EntryExitLog>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void AddCheckConstraint<TEntity>(EntityTypeBuilder<TEntity> entity, string name, string sql)
        where TEntity : class
    {
        entity.ToTable(table => table.HasCheckConstraint(name, sql));
    }
}
