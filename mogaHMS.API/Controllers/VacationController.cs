using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.HR.EmployeeAdvance;
using mogaHMS.Domain.Enums;
using mogaHMS.Domain.Interfaces.HR_Module;
using mogaHMS.Domain.Wrappers;
using System.Runtime.Serialization;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VacationController : SecureApiController
    {
        private readonly IVacationService _vacationService;
        public VacationController(IVacationService vacationService)
        {
            _vacationService = vacationService;
        }

        [HttpPost]
        [Route("GetAllEmployeeVacationsData")]
        public async Task<IActionResult> GetAllEmployeeVacationsData([FromBody] SearchRequest model)
        {

            var response = await _vacationService.GetAllEmployeeVacationsDataAsync(model);


            if (!response.IsSuccess || response.Result == null)
                return BadRequest(ApiResponse<string>.Failure(AppErrors.TransactionFailed));


            var data = response.Result;


            var pagedResult = new PagedResponse<EmployeeVacationDto>(
                data.Data,
                data.TotalCount,
                model.PageNumber,
                model.PageSize
            );

            return Ok(ApiResponse<PagedResponse<EmployeeVacationDto>>.Success(AppErrors.Success, pagedResult));
        }



        [HttpPost]
        [Route("GetVacationsByEmployeeId")]
        public IActionResult GetVacationsByEmployeeId(int EmployeeId, SearchRequest Model)
        {
            var data = _vacationService.GetVacationsByEmployeeId(EmployeeId, Model);
            var result = new PagedResponse<EmployeeVacationDto>(data, data.FirstOrDefault()?.TotalCount ?? 0, Model.PageNumber, Model.PageSize);
            return Ok(result);
        }
        [HttpPost]
        [Route("AddNewEmployeeVacation")]
        public async Task<IActionResult> AddNewEmployeeVacation(int EmployeeId, EmployeeVacationDto model)
        {
            var result = await _vacationService.AddNewEmployeeVacation(EmployeeId, model);
            return Ok(result);
        }

        [HttpPost]
        [Route("EditEmployeeVacation")]
        public async Task<IActionResult> EditVacation(int EmployeeId, EmployeeVacationDto model)
        {
            var result = await _vacationService.EditVacation(EmployeeId, model);

            return Ok(result);
        }

        [HttpGet]
        [Route("DeleteVacation")]
        public async Task<IActionResult> DeleteVacation(int VacationId)
        {
            var result = await _vacationService.DeleteVacation(VacationId);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetVacationTypes")]
        public IActionResult GetVacationTypes()
        {
            var types = Enum.GetValues(typeof(VacationType))
                .Cast<VacationType>()
                .Select(e => new
                {
                    Id = (int)e,
                    Name = GetEnumDisplayName(e)
                })
                .ToList();

            return Ok(types);
        }

        private static string GetEnumDisplayName(VacationType type)
        {
            var member = type.GetType().GetMember(type.ToString()).FirstOrDefault();
            var attribute = member?.GetCustomAttributes(false)
                .OfType<EnumMemberAttribute>()
                .FirstOrDefault();

            return attribute?.Value ?? type.ToString();
        }

    }
}
