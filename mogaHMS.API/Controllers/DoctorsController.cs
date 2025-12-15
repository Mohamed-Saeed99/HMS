using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.Settings;
using mogaHMS.Domain.Interfaces.Settings;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers.Settings
{
    [ApiController]
    [Route("api/doctors")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _service;

        public DoctorsController(IDoctorService service)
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
        public async Task<IActionResult> Create([FromForm] DoctorRequest request)
            => Ok(await _service.CreateAsync(request));

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromForm] DoctorRequest request)
            => Ok(await _service.UpdateAsync(id, request));

        //[HttpDelete("{id:int}")]
        //public async Task<IActionResult> Delete(int id)
        //    => Ok(await _service.DeleteAsync(id));
    }
}
