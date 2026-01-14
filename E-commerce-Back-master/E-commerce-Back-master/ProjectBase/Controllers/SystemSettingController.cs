using Microsoft.AspNetCore.Mvc;
using ProjectBase.Services.IServices;
using System.Threading.Tasks;

namespace ProjectBase.Controllers
{
    [ApiController]
    [Route("api/system-settings")]
    public class SystemSettingController : ControllerBase
    {
        private readonly ISettingService _settingService;

        public SystemSettingController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? name)
        {
            var settings = await _settingService.GetFilteredSettingsAsync(name);
            return Ok(settings);
        }
    }
}