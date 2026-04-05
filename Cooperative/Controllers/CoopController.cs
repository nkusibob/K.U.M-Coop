using Business.Cooperative;
using Cooperative.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Cooperative;
using System;

namespace Cooperative.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoopController : ControllerBase
    {
        private readonly IFinanceComputationService _financeService;
        private readonly CooperativeContext _context;

        public CoopController(
        IFinanceComputationService financeComputationService,
        CooperativeContext context)
        {
            _financeService = financeComputationService
                ?? throw new ArgumentNullException(nameof(financeComputationService));
            _context = context ?? throw new ArgumentNullException(nameof(context));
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
        /// <summary>
        /// Retrieves a cooperative by its identifier.
        /// </summary>
        /// <param name="id">Cooperative identifier.</param>
        /// <returns>
        /// 200 with <see cref="CoopDetailsResponse"/> when found, 404 otherwise.
        /// </returns>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CoopDetailsResponse>> GetById(int id)
        {
            var coop = await _context.Coop
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCoop == id);

            if (coop is null)
            {
                return NotFound();
            }

            return Ok(new CoopDetailsResponse(coop.IdCoop, coop.CoopName, coop.Budget));
        }
    }
}