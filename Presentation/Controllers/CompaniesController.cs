using Entities.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Service.Service.Contracts;
using Shared.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presentation.ModelBinders;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers
{
    //[ApiVersion("1.0")]
    [Route("api/companies")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]

    public class CompaniesController : ControllerBase
    {
        private readonly IServiceManager _service;
        public CompaniesController(IServiceManager service) => _service = service;
        // GET: api/<CompaniesController> [All Companies]
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async  Task<IActionResult> GetCompanies()
        {
            var companies = await _service.CompanyService.GetAllCompaniesAsync(trackChanges: false);
                return Ok(companies);
            
        }
        // GET api/<CompaniesController>/5 [Single Company]
        [HttpGet("{id:Guid}", Name = "CompanyById") ]
        public async Task<IActionResult> GetCompany(Guid id)
        {
            var company =await _service.CompanyService.GetCompanyAsync(id, trackChanges: false);
            
                return Ok(company);

        }
        // GET api/<CompaniesController>/collection [GET Company Collection]
        [HttpGet("collection/({ids})", Name = "CompanyCollection")]
        public async Task<IActionResult> GetCompanyCollection([ModelBinder(BinderType = typeof(ArrayModelBinder))] IEnumerable<Guid> ids)
        {
            var companies = await _service.CompanyService.GetByIdsAsync(ids, trackChanges: false);
            return Ok(companies);
        }
        // POST api/<CompaniesController> [Create Company]
        [HttpPost]
        [ServiceFilter(typeof(ValidationFilterAttribute))]

        public async Task<IActionResult> CreateCompany([FromBody]CompanyForCreationDto company)
        {
            var createdCompany =await _service.CompanyService.CreateCompanyAsync(company);
            return CreatedAtRoute("CompanyById", new { id = createdCompany.Id },createdCompany);
        }
       
        // POST api/<CompaniesController>/collection [Create Company Collection]
        [HttpPost("collection")] 
        public async Task<IActionResult> CreateCompanyCollection([FromBody] IEnumerable<CompanyForCreationDto> companyCollection) 
        {
            var result = await _service.CompanyService.CreateCompanyCollectionAsync(companyCollection);
            return CreatedAtRoute("CompanyCollection", new { result.ids }, result.companies);
        }
        // DELETE api/<CompaniesController>/5 [DELETE Company]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCompany(Guid id) 
        {
            await _service.CompanyService.DeleteCompanyAsync(id, trackChanges: false);
            return NoContent();
        }
        // PUT api/<CompaniesController>/5 [UPDATE Company]
        [HttpPut("{id:guid}")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] CompanyForUpdateDto company)
        {
           await _service.CompanyService.UpdateCompanyAsync(id, company, trackChanges: true);
            return NoContent();
        }
        // OPTIONS api/<CompaniesController>/options [Get Company Options]
        [HttpOptions]
        public IActionResult GetCompaniesOptions()
        {
            Response.Headers.Add("Allow", "GET, OPTIONS, POST");
            return Ok();
        }
    }
    
}
