using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaHMS.Domain.Contracts.AccountingModule.CostCenterTree;
using mogaHMS.Domain.Interfaces.AccountingGuidance;
using mogaHMS.Domain.Wrappers;

namespace mogaHMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CostCenterTreeController(ICostCenterTreeService costCenterTreeService) : SecureApiController
    {
        private readonly ICostCenterTreeService _costCenterTreeService = costCenterTreeService;
        /*
        [HttpPost]
        [Route("CreateNewCostCenter")]
        public async Task<IActionResult> CreateNewCostCenter(CostCenterTreeModel Model)
        {
            var results = await _costCenterTreeService.CreateNewCostCenter(Model);
            return results.IsSuccess ? Ok(results) : BadRequest(results);
        }

        [HttpPost]
        [Route("UpdateCostCenterTree")]
        public async Task<IActionResult> UpdateCostCenterTree(int CostCenterId, CostCenterTreeModel Model)
        {
            var results = await _costCenterTreeService.UpdateCostCenterTree(CostCenterId, Model);
            return results.IsSuccess ? Ok(results) : BadRequest(results);
        }

        [HttpGet]
        [Route("GenerateCostCenterNumber")]
        public IActionResult GenerateCostCenterNumber(int? ParentCostCenterId)
        {
            int? id = ParentCostCenterId == 0 ? null : ParentCostCenterId;
            var results = _costCenterTreeService.GenerateCostCenterNumber(id);
            return Ok(results);
        }

        [HttpGet]
        [Route("DeleteCostCenterTree")]
        public async Task<IActionResult> DeleteCostCenterTree(int CostCenterId)
        {
            var results = await _costCenterTreeService.DeleteCostCenterTree(CostCenterId);
            return results.IsSuccess ? Ok(results) : BadRequest(results);
        }

        [HttpGet]
        [Route("GetCostCenterTreeHierarchicalData")]
        public IActionResult GetCostCenterTreeHierarchicalData(string? SearchText)
        {
            var results = _costCenterTreeService.GetCostCenterTreeHierarchicalData(SearchText);
            return Ok(results);
        }

        [HttpGet]
        [Route("GetCostCenterTreeData")]
        public async Task<List<CostCenterTree>> GetCostCenterTreeData(string? SearchText)
        {
            return await _costCenterTreeService.GetCostCenterTreeDataBySearch(SearchText);
        }
        */

        [HttpPost]
        public async Task<IActionResult> CreateCostCenter([FromBody] CostCenterTreeRequest request, CancellationToken cancellationToken)
        {
            var result = await _costCenterTreeService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCostCenters([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _costCenterTreeService.GetAllAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCostCenterById(int id, CancellationToken cancellationToken)
        {
            var result = await _costCenterTreeService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCostCenter(int id, [FromBody] CostCenterTreeRequest request, CancellationToken cancellationToken)
        {
            var result = await _costCenterTreeService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCostCenter(int id, CancellationToken cancellationToken)
        {
            var result = await _costCenterTreeService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet("GenerateCostCenterNumber/{parentId?}")]
        public async Task<IActionResult> GenerateCostCenterNumber(int? parentId, CancellationToken cancellationToken)
        {
            int? id = parentId == 0 ? null : parentId;
            var result = await _costCenterTreeService.GenerateCostCenterNumberAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("GetCostCenterTreeHierarchicalData")]
        public async Task<IActionResult> GetHierarchicalCostCenters(string? searchText, CancellationToken cancellationToken)
        {
            var result = await _costCenterTreeService.GetHierarchicalAsync(searchText, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
