using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using DataEntity.ViewModels.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectBase.Services.IServices;

namespace ProjectBase.Controllers
{
    [ApiController]
    [Route("api/content/banners")]
    public class BannersController : ControllerBase
    {
        private readonly IBannerService _service;

        public BannersController(IBannerService service)
        {
            _service = service;
        }
 
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<BannerDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

 
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(typeof(BannerDto), 200)]
        public async Task<IActionResult> Create([FromBody] BannerCreateRequest req)
        {
            try
            {
                var dto = await _service.CreateAsync(req);
                return Ok(dto);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message, field = ex.ParamName });
            }
        }

       
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(typeof(BannerDto), 200)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] BannerUpdateRequest req)
        {
            try
            {
                var dto = await _service.UpdateAsync(id, req);
                return Ok(dto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message, field = ex.ParamName });
            }
        }

         
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
