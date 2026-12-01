using System.ComponentModel;
using EnquiryApi.Data;
using EnquiryApi.Models.DTOs;
using EnquiryApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using EnquiryApi.Models.Domain;

namespace EnquiryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnquiryController(EnquiryDbContext dbContext, IEnquiry iEnquiry) : ControllerBase
    {
        private readonly EnquiryDbContext _dbContext = dbContext;


        [HttpPost]
        public async Task<IActionResult> AddEnquiry(AddEnquiryRequestDto addEnquiryRequestDto)
        {
            var enquiryDomain = new Enquiry
            {
                customerName = addEnquiryRequestDto.customerName ?? string.Empty,
                customerEmail = addEnquiryRequestDto.customerEmail ?? string.Empty,
                customerPhone = addEnquiryRequestDto.customerPhone ?? string.Empty,
                message = addEnquiryRequestDto.message ?? string.Empty,
                categoryId = addEnquiryRequestDto.categoryId,
                statusId = addEnquiryRequestDto.statusId,
                enquiryType = addEnquiryRequestDto.enquiryType ?? string.Empty,
                feedback = addEnquiryRequestDto.feedback ?? string.Empty,
            };

            var result = await iEnquiry.AddEnquiryAsync(enquiryDomain);

            var enquirydto = new EnquiryDto
            {
                customerName = result.customerName ?? string.Empty,
                customerEmail = result.customerEmail ?? string.Empty,
                customerPhone = result.customerPhone ?? string.Empty,
                message = result.message ?? string.Empty,
                categoryId = result.categoryId,
                statusId = result.statusId,
                enquiryType = result.enquiryType ?? string.Empty,
                feedback = result.feedback ?? string.Empty,
            };

            return Ok(enquirydto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEnquiry()
        {
            var enquiryDomain = await iEnquiry.GetAllEnquiriesAsync();


            var enquirydto = new List<EnquiryDto>();

            foreach (var enquiry in enquirydto)
            {
                enquirydto.Add(new EnquiryDto()
                {
                    customerName = enquiry.customerName ?? string.Empty,
                    customerEmail = enquiry.customerEmail ?? string.Empty,
                    customerPhone = enquiry.customerPhone ?? string.Empty,
                    message = enquiry.message ?? string.Empty,
                    categoryId = enquiry.categoryId,
                    statusId = enquiry.statusId,
                    enquiryType = enquiry.enquiryType ?? string.Empty,
                    feedback = enquiry.feedback ?? string.Empty,
                });
            }

            return Ok(enquirydto);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetEnquiryById([FromRoute] int id)
        {
            var result = await iEnquiry.GetEnquiryByIdAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            var enquirydto = new EnquiryDto
            {
                customerName = result.customerName ?? string.Empty,
                customerEmail = result.customerEmail ?? string.Empty,
                customerPhone = result.customerPhone ?? string.Empty,
                message = result.message ?? string.Empty,
                categoryId = result.categoryId,
                statusId = result.statusId,
                enquiryType = result.enquiryType ?? string.Empty,
                feedback = result.feedback ?? string.Empty,
            };

            return Ok(result);
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateEnquiry([FromRoute] int id, EnquiryDto enquiryDto)
        {
            var enquiryDomain = new Enquiry
            {
                customerName = enquiryDto.customerName ?? string.Empty,
                customerEmail = enquiryDto.customerEmail ?? string.Empty,
                customerPhone = enquiryDto.customerPhone ?? string.Empty,
                message = enquiryDto.message ?? string.Empty,
                categoryId = enquiryDto.categoryId,
                statusId = enquiryDto.statusId,
                enquiryType = enquiryDto.enquiryType ?? string.Empty,
                feedback = enquiryDto.feedback ?? string.Empty,
            };

            var result = await iEnquiry.UpdateEnquiryAsysnc(id, enquiryDomain);

            var enquirydto = new EnquiryDto
            {
                customerName = result.customerName ?? string.Empty,
                customerEmail = result.customerEmail ?? string.Empty,
                customerPhone = result.customerPhone ?? string.Empty,
                message = result.message ?? string.Empty,
                categoryId = result.categoryId,
                statusId = result.statusId,
                enquiryType = result.enquiryType ?? string.Empty,
                feedback = result.feedback ?? string.Empty,
            };

            return Ok(enquirydto);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteEnquiry([FromRoute] int id)
        {
            var result = await iEnquiry.DeleteEnquiryAsync(id);
            return Ok(result);
        }
    }
}