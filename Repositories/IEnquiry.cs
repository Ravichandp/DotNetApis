using EnquiryApi.Models.Domain;

namespace EnquiryApi.Repositories;

public interface IEnquiry
{
    Task<List<Enquiry>> GetAllEnquiriesAsync();

    Task<Enquiry> AddEnquiryAsync(Enquiry enquiry);

    Task<Enquiry> GetEnquiryByIdAsync(int id);

    Task<Enquiry> DeleteEnquiryAsync(int id);

    Task<Enquiry> UpdateEnquiryAsysnc(int id, Enquiry enquiry);
}