namespace EnquiryApi.Models.Domain;

public class Enquiry
{
// "enquiryId": 0,
// "customerName": "string",
// "customerEmail": "user@example.com",
// "customerPhone": "string",
// "message": "string",
// "categoryId": 0,
// "statusId": 0,
// "enquiryType": "string",
// "isConverted": true,
// "enquiryDate": "2026-01-01T09:00:00Z",
// "followUpDate": "2026-01-01T09:00:00Z",
// "feedback": "string"

    public int enquiryId { get; set; }
    public string customerName { get; set; }
    public string customerPhone { get; set; }
    public string customerEmail { get; set; }
    public string message { get; set; }
    public int categoryId { get; set; }
    public int statusId { get; set; }
    public string enquiryType { get; set; }
    public DateTime enquiryDate { get; set; }
    public DateTime followUpDate { get; set; }
    public string feedback { get; set; }
}