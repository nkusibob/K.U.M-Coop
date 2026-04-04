using Business.Cooperative;
using Microsoft.AspNetCore.Mvc;
using Model.Cooperative;
using System;

namespace Cooperative.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoopController : ControllerBase
    {
        private readonly IFinanceComputationService _financeService;

        public CoopController(IFinanceComputationService financeComputationService)
        {
            _financeService = financeComputationService
                ?? throw new ArgumentNullException(nameof(financeComputationService));
        }

        [HttpPost("finance")]
        public ActionResult<FinanceComputedResult> ComputeFinance(
            [FromBody] FinanceRequestDto request)
        {
            if (request == null)
                return BadRequest("Request body is required.");

            if (request.FinanceInput == null)
                return BadRequest("FinanceInput is required.");

            if (request.SoldLivestock == null)
                return BadRequest("SoldLivestock is required.");

            if (request.Expenses == null)
                return BadRequest("Expenses is required.");

            var result = _financeService.Compute(
                request.FinanceInput,
                request.SoldLivestock);

            return Ok(result);
        }
    }
}