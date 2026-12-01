namespace EnquiryApi.Models.DTOs;

public class EnquiryDto
{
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