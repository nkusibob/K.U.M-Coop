using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Web.Cooperation.Areas.AdminCoop.Services;

namespace Web.Cooperation.Areas.AdminCoop.Controllers
{
    [Area("AdminCoop")]
    [Authorize(Policy = "RequireAdminRole")]
    [Route("AdminCoop/[controller]/[action]/{id?}")]
    public class CoopsController : Controller
    {
  
        private readonly ICoopReadApiClient _coopReadApiClient;

        public CoopsController(ICoopReadApiClient coopReadApiClient)
        {
           
            _coopReadApiClient = coopReadApiClient;
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coop = await _coopReadApiClient.GetByIdAsync(id.Value, HttpContext.RequestAborted);
            if (coop == null)
            {
                return NotFound();
            }

            return View(coop);
        }
    }
}