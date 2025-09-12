using Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CleanArchitecture_RamunisRent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataController : ControllerBase
    {
        // GET: api/<AuthController>
        private readonly IAuthenticationService _authService;

        public DataController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var ctx1 = ControllerContext.HttpContext;
            var ident = ctx1.User.Identity;

            var un = "";
            var status = "";
            if (ident is not null && ident.IsAuthenticated) { un = ident.Name; status = "IsAuthenticated"; } else { status = "User is not Authenticated"; return Ok("Access Denied!"); }
            ;

            var createdUser = _authService.GetData(un);


            return Ok(createdUser);
        }
    }
    }
