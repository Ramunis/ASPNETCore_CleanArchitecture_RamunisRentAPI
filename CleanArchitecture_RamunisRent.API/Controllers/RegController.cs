using Application.UseCases;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture_RamunisRent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegController : ControllerBase
    {
        // GET: api/<RegController>
        private readonly IAuthenticationService _authService;

        public RegController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            var createdUser = _authService.Register(user.Username, user.Password);

            var response = new
            {
                status = createdUser.Status,
                username = createdUser.Username
            };

          
            return Ok(response);
        }


    }
}
