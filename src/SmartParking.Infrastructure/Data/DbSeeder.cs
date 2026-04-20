using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await dbContext.Database.MigrateAsync();

        if (!await dbContext.Roles.AnyAsync())
        {
            dbContext.Roles.AddRange(
                new Role { RoleName = "Admin", Description = "System administrator" },
                new Role { RoleName = "Customer", Description = "Customer who books slots" });
        }

        if (!await dbContext.TimeSlots.AnyAsync())
        {
            dbContext.TimeSlots.AddRange(
                new TimeSlot { Name = "Morning", StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(12, 0) },
                new TimeSlot { Name = "Afternoon", StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(16, 0) },
                new TimeSlot { Name = "Evening", StartTime = new TimeOnly(16, 0), EndTime = new TimeOnly(21, 0) });
        }

        await dbContext.SaveChangesAsync();

        if (!await dbContext.Users.AnyAsync(x => x.Email == "admin@smartparking.local"))
        {
            var adminRoleId = await dbContext.Roles
                .Where(x => x.RoleName == "Admin")
                .Select(x => x.RoleId)
                .SingleAsync();

            var admin = new User
            {
                FullName = "System Admin",
                Email = "admin@smartparking.local",
                PhoneNumber = "9999999999",
                RoleId = adminRoleId,
                IsActive = true
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");
            dbContext.Users.Add(admin);
        }

        if (!await dbContext.ParkingLocations.AnyAsync())
        {
            var location = new ParkingLocation
            {
                Name = "Downtown Central Parking",
                Address = "123 Main Street",
                City = "Chicago",
                IsActive = true
            };

            dbContext.ParkingLocations.Add(location);
            await dbContext.SaveChangesAsync();

            dbContext.ParkingSlots.AddRange(
                new ParkingSlot { LocationId = location.LocationId, SlotNumber = "A-101", VehicleType = VehicleType.Car, Status = ParkingSlotStatus.Available },
                new ParkingSlot { LocationId = location.LocationId, SlotNumber = "A-102", VehicleType = VehicleType.SUV, Status = ParkingSlotStatus.Available },
                new ParkingSlot { LocationId = location.LocationId, SlotNumber = "B-201", VehicleType = VehicleType.Bike, Status = ParkingSlotStatus.Available },
                new ParkingSlot { LocationId = location.LocationId, SlotNumber = "EV-01", VehicleType = VehicleType.EV, Status = ParkingSlotStatus.Available });
        }

        await dbContext.SaveChangesAsync();
    }
}
