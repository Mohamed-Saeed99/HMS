using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.AccountingModule.AccountTree;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Wrappers;
using Swashbuckle.AspNetCore.Annotations;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountingController : ControllerBase
    {
        private readonly IAccountTreeService _accountTreeService;
        private readonly IAccountTypeService _accountTypeService;

        public AccountingController(IAccountTreeService accountTreeService, IAccountTypeService accountTypeService)
        {
            _accountTreeService = accountTreeService;
            _accountTypeService = accountTypeService;
        }

        [HttpPost("AccountTree/Add")]
        public async Task<IActionResult> AddAccountTree(AccountTreeRequest model)
        {
            var result = await _accountTreeService.CreateAsync(model);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("AccountTree/Update/{id}")]
        public async Task<IActionResult> UpdateAccountTree(int id, AccountTreeRequest model)
        {
            var result = await _accountTreeService.UpdateAsync(id, model);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("AccountTree/Delete/{id}")]
        public async Task<IActionResult> DeleteAccountTree(int id)
        {
            var result = await _accountTreeService.DeleteAsync(id);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("AccountTree/{id}")]
        public async Task<IActionResult> GetAccountTreeById(int id)
        {
            var result = await _accountTreeService.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet("AccountTree")]
        public async Task<IActionResult> GetAllAccountTree([FromQuery] SearchRequest request)
        {
            var result = await _accountTreeService.GetAllAsync(request);
            return Ok(result);
        }

        [HttpGet("AccountTree/Hierarchical")]
        public async Task<IActionResult> GetAccountTreeHierarchical([FromQuery] string? searchText)
        {
            var result = await _accountTreeService.GetHierarchicalAsync(searchText);
            return Ok(result);
        }

        [HttpGet("AccountTree/GenerateNumber")]
        public async Task<IActionResult> GenerateAccountNumber(int? parentAccountId)
        {
            var result = await _accountTreeService.GenerateAccountNumberAsync(parentAccountId);
            return Ok(result);
        }


        //[HttpPost("import")]
        //[Consumes("multipart/form-data")]
        //[SwaggerOperation(Summary = "Import Account tree from Excel file",
        //          Description = "Upload Excel file to import multiple Account tree")]
        //public async Task<IActionResult> ImportFromExcel([FromForm] LeadImportRequest request, CancellationToken cancellationToken)
        //{
        //    if (request.File == null || request.File.Length == 0)
        //        return BadRequest("لم يتم رفع الملف");

        //    using var stream = request.File.OpenReadStream();
        //    var result = await _accountTreeService.ImportAccountTreeFromExcel(stream, cancellationToken);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}

        //[HttpPost("AccountType/Add")]
        //public async Task<IActionResult> AddAccountType(AccountTypeRequest model)
        //{
        //    var result = await _accountTypeService.CreateAsync(model);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}

        //[HttpPut("AccountType/Update/{id}")]
        //public async Task<IActionResult> UpdateAccountType(int id, AccountTypeRequest model)
        //{
        //    var result = await _accountTypeService.UpdateAsync(id, model);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}

        //[HttpDelete("AccountType/Delete/{id}")]
        //public async Task<IActionResult> DeleteAccountType(int id)
        //{
        //    var result = await _accountTypeService.DeleteAsync(id);
        //    return result.IsSuccess ? Ok(result) : BadRequest(result);
        //}

        //[HttpGet("AccountType/{id}")]
        //public async Task<IActionResult> GetAccountTypeById(int id)
        //{
        //    var result = await _accountTypeService.GetByIdAsync(id);
        //    return result.IsSuccess ? Ok(result) : NotFound(result);
        //}

        //[HttpGet("AccountType")]
        //public async Task<IActionResult> GetAllAccountTypes([FromQuery] SearchRequest request)
        //{
        //    var result = await _accountTypeService.GetAllAsync(request);
        //    return Ok(result);
        //}

    }


    //public class AccountTreeController : BaseApiController
    //{
    //    private readonly IAccountTreeService _accountTreeService;
    //    public AccountTreeController(IAccountTreeService accountTreeService)
    //    {
    //        _accountTreeService = accountTreeService;
    //    }

    //    [HttpPost]
    //    [Route("AddNewAccount")]
    //    public async Task<IActionResult> AddNewAccount(AccountTreeModel Model)
    //    {
    //        var results = await _accountTreeService.AddNewAccount(Model);
    //        return results.IsSuccess ? Ok(results) : BadRequest(results);
    //    }
    //    [HttpGet]
    //    [Route("GenerateAccountNumber")]

    //    public IActionResult GenerateAccountNumber(int? ParentAccountId)
    //    {
    //        int? id = ParentAccountId == 0 ? null : ParentAccountId;
    //        var results = _accountTreeService.GenerateAccountNumber(id);
    //        return Ok(results);
    //    }

    //    [HttpPost]
    //    [Route("EditAccountTree")]

    //    public async Task<IActionResult> EditAccountTree(int AccountId, AccountTreeModel Model)
    //    {
    //        var results = await _accountTreeService.EditAccountTree(AccountId, Model);
    //        return results.IsSuccess ? Ok(results) : BadRequest(results);
    //    }
    //    [HttpGet]
    //    [Route("DeleteAccountTree")]

    //    public async Task<IActionResult> DeleteAccountTree(int AccountId)
    //    {
    //        var results = await _accountTreeService.DeleteAccountTree(AccountId);
    //        return results.IsSuccess ? Ok(results) : BadRequest(results);
    //    }

    //    [HttpGet]
    //    [Route("GetAccountTreeData")]
    //    public IActionResult GetAccountTreeData(string? SearchText)
    //    {
    //        var results = _accountTreeService.GetAccountTreeData(SearchText);
    //        return Ok(results);
    //    }

    //    [HttpGet]
    //    [Route("GetAccountTreeHierarchicalData")]
    //    public IActionResult GetAccountTreeHierarchicalData(string? SearchText)
    //    {
    //        var results = _accountTreeService.GetAccountTreeHierarchicalData(SearchText);
    //        return Ok(results);
    //    }

    //    [HttpGet]
    //    [Route("GetAccountsSelector")]
    //    public List<SelectorDataModel> GetAccountsSelector(bool? IsGroup)
    //    {
    //        return _accountTreeService.GetAccountsSelector(IsGroup);
    //    }

    //    [HttpGet]
    //    [Route("GetAccountTypes")]
    //    public List<SelectorDataModel> GetAccountTypes()
    //    {
    //        return _accountTreeService.GetAccountTypes();
    //    }

    //    [HttpGet]
    //    [Route("GetCurrencySelector")]
    //    public List<SelectorDataModel> GetCurrencySelector()
    //    {
    //        return _accountTreeService.GetCurrencySelector();
    //    }

    //    [HttpGet]
    //    [Route("GetCostCenterSelector")]
    //    public List<SelectorDataModel> GetCostCenterSelector(bool IsParent)
    //    {
    //        return _accountTreeService.GetCostCenterSelector(IsParent);
    //    }
    //}
}
