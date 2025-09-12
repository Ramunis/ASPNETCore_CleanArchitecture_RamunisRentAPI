using Application.UseCases;
using Domain.Entities;
using Infrastructure.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture_RamunisRent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        // GET: api/<RegController>
        private readonly IAuthenticationService _authService;

        public LoginController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoginForm user)
        {
            var createdUser = _authService.Login(user.Username, user.Password);

            var response = new
            {
                token = createdUser.Token,
                username = createdUser.Username
            };
         
            return Ok(response);
        }


    }
}
