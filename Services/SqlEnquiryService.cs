using EnquiryApi.Data;
using EnquiryApi.Models.Domain;
using EnquiryApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EnquiryApi.Services;

public class SqlEnquiryService(EnquiryDbContext dbContext) : IEnquiry
{
    private readonly EnquiryDbContext _dbContext = dbContext;

    public async Task<List<Enquiry>> GetAllEnquiriesAsync()
    {
        return await dbContext.Enquiries.ToListAsync();
    }

    public async Task<Enquiry> AddEnquiryAsync(Enquiry enquiry)
    {
        await dbContext.Enquiries.AddAsync(enquiry);
        await dbContext.SaveChangesAsync();

        return enquiry;
    }

    public async Task<Enquiry> GetEnquiryByIdAsync(int id)
    {
        return await dbContext.Enquiries.FirstOrDefaultAsync((x) => x.enquiryId == id);
    }

    public async Task<Enquiry> DeleteEnquiryAsync(int id)
    {
        var exists = await dbContext.Enquiries.FirstOrDefaultAsync((x) => x.enquiryId == id);

        if (exists != null)
        {
            return null;
        }

        dbContext.Enquiries.Remove(exists);
        await dbContext.SaveChangesAsync();

        return exists;
    }

    public async Task<Enquiry> UpdateEnquiryAsysnc(int id, Enquiry enquiry)
    {
        var exists = await dbContext.Enquiries.FirstOrDefaultAsync((x) => x.enquiryId == id);

        if (exists != null)
        {
            return null;
        }

        await dbContext.SaveChangesAsync();
    }
}