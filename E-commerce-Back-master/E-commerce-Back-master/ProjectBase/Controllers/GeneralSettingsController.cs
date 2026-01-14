using System.Net.Mime;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers
{
    [ApiController]
    [Route("api/settings/general")]
    public class GeneralSettingsController : ControllerBase
    {
        private readonly IGeneralSettingsService _service;

        public GeneralSettingsController(IGeneralSettingsService service)
        {
            _service = service;
        }

 
        [HttpGet]
        [ProducesResponseType(typeof(GeneralSettingsResponse), 200)]
        public async Task<IActionResult> Get()
        {
            var data = await _service.GetAsync();
            return Ok(data);
        }

 
        [HttpPut]
        [Authorize(Roles = "Admin")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(typeof(GeneralSettingsResponse), 200)]
        public async Task<IActionResult> Update([FromBody] UpdateGeneralSettingsRequest req)
        {
            var updated = await _service.UpdateAsync(req);
            return Ok(updated);
        }
    }
}
