using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Interfaces.Patients;
using mogaHMS.Domain.Wrappers;
using mogaHMS.Services.Services.PatientModule;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : SecureApiController
    {
        private readonly IPatientService _service;

        public PatientsController(IPatientService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] SearchRequest request)
            => Ok(await _service.GetAllAsync(request));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpGet("{id:int}/medical-timeline")]
        public async Task<IActionResult> Timeline(int id)
            => Ok(await _service.GetPatientMedicalTimelineAsync(id));

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
            => Ok(await _service.GetPatientsSummaryAsync());

        [HttpGet("by-phone")]
        public async Task<IActionResult> GetByPhone([FromQuery] string phone,CancellationToken cancellationToken)
        {
            var result = await _service.GetByPhoneAsync(phone, cancellationToken);
            return Ok(result);
        }

    }
}
