using Application.UseCases;
using Domain.Entities;
using Infrastructure.DTO;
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
        public async Task<IActionResult> Create(RegisterForm user)
        {
            var createdUser = _authService.Register(user.Username, user.Password, user.Name, user.Surname, user.City, user.Email, user.Phone, user.Dat);

            var response = new
            {
                status = createdUser.Status,
                username = createdUser.Username
            };

          
            return Ok(response);
        }


    }
}
