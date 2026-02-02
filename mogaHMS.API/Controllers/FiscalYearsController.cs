using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.AccountingModule.FiscalYears;
using mogaHMS.Domain.Interfaces.AccountingModule;

namespace mogaHMS.API.Controllers;

public class FiscalYearsController(IFiscalYearService fiscalYearService) : SecureApiController
{
    private readonly IFiscalYearService _fiscalYearService = fiscalYearService;

    [HttpPost("fiscalyear/create")]
    public async Task<IActionResult> CreateAsync([FromBody] FiscalYearRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _fiscalYearService.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }


    [HttpPost("fiscalyear/close-latest")]
    public async Task<IActionResult> CloseLatestFiscalYear(CancellationToken cancellationToken)
    {
        var result = await _fiscalYearService.CloseLatestFiscalYearAsync(cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

}

