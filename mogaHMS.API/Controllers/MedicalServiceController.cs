using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers.Settings
{
    [ApiController]
    [Route("api/medical-services")]
    public class MedicalServicesController : SecureApiController
    {
        private readonly IMedicalService _service;

        public MedicalServicesController(IMedicalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] SearchRequest request)
            => Ok(await _service.GetAllAsync(request));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicalServiceRequest request)
            => Ok(await _service.CreateAsync(request));

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicalServiceRequest request)
            => Ok(await _service.UpdateAsync(id, request));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteAsync(id));
    }
}
