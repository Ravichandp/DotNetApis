using EnquiryApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace EnquiryApi.Data;

public class EnquiryDbContext(DbContextOptions<EnquiryDbContext> dbContextOptions) : DbContext(dbContextOptions)
{
    public DbSet<Enquiry> Enquiries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var category = new List<Category>()
        {
            new()
            {
                categoryId = 1,
                categoryName = "Mobiles",
                isActive = true
            },
            new()
            {
                categoryId = 2,
                categoryName = "Vehicles",
                isActive = false
            }
        };
        modelBuilder.Entity<Category>().HasData(category);

        var status = new List<Status>()
        {
            new()
            {
                statusId = 1,
                statusName = "Pending",
                isActive = true
            },
            new()
            {
                statusId = 2,
                statusName = "In Progress",
                isActive = true
            },
            new()
            {
                statusId = 4,
                statusName = "Closed",
                isActive = true
            },

            new()
            {
                statusId = 3,
                statusName = "On Hold",
                isActive = true
            }
        };
        modelBuilder.Entity<Status>().HasData(status);


        var enquiries = new List<Enquiry>()
        {
            new()
            {
                enquiryId = 1,
                categoryId = 1,
                statusId = 1,
                customerName = "Test",
                customerEmail = "test@gmail.com",
                customerPhone = "9988997799",
                message = "THis is test message",
                enquiryDate = new DateTime(2026, 11, 29, 0, 0, 0, DateTimeKind.Utc),
                feedback = "This is test feedback",
                enquiryType = "New",
                followUpDate = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc),
            }
        };
        modelBuilder.Entity<Enquiry>().HasData(enquiries);
    }
}