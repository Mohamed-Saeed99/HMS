using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsuranceCompaniesController(IInsuranceCompanyService insuranceCompanyService) : SecureApiController
    {
        private readonly IInsuranceCompanyService _insuranceCompanyService = insuranceCompanyService;
        [HttpPost("")]

        public async Task<IActionResult> Create(
           [FromBody] InsuranceCompanyCreateRequest request,
           CancellationToken cancellationToken)
        {
            var result = await _insuranceCompanyService
                .CreateInsuranceCompanyAsync(request, cancellationToken);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAll(
            [FromQuery] SearchRequest searchRequest,
            CancellationToken cancellationToken)
        {
            var result = await _insuranceCompanyService
                .GetAllInsuranceCompaniesAsync(searchRequest, cancellationToken);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _insuranceCompanyService
                .GetInsuranceCompanyByIdAsync(id, cancellationToken);

            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] InsuranceCompanyCreateRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _insuranceCompanyService
                .UpdateInsuranceCompanyAsync(id, request, cancellationToken);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Inactivate(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _insuranceCompanyService
                .InactiveInsuranceCompanyAsync(id, cancellationToken);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
