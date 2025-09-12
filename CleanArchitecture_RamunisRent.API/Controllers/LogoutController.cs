using Application.UseCases;
using Domain.DTO;
using Infrastructure.DTO;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture_RamunisRent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogoutController : ControllerBase
    {
        // GET: api/<AuthController>


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(HttpContext context)
        {
            await context.SignOutAsync();

            return Ok();
        }
    }
}
