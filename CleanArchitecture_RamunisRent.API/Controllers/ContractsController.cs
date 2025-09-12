using Application.UseCases;
using Domain.DTO;
using Domain.Entities;
using Infrastructure.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace CleanArchitecture_RamunisRent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractsController : ControllerBase
    {
        // GET: api/<AuthController>
        private readonly IContractService _contractsService;

        public ContractsController(IContractService contractsService)
        {
            _contractsService = contractsService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(ContractForm contract)
        {
            var context = ControllerContext.HttpContext;
            var ident = context.User.Identity;

            var un = "";
            var status = "";
            if (ident is not null && ident.IsAuthenticated) { un = ident.Name; status = "IsAuthenticated"; } else { status = "User is not Authenticated"; return Ok("Access Denied!"); }
            ;

            var createdUser = _contractsService.CreateContracts(contract, un);


            return Ok(createdUser);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contract = await _contractsService.GetAllContracts();
            return Ok(contract);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _contractsService.GetByIdContracts(id);
            if (contract == null)
            {
                return NotFound();
            }
            return Ok(contract);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update(ContractForm contract)
        {
            var context = ControllerContext.HttpContext;
            var ident = context.User.Identity;

            var un = "";
            var status = "";
            if (ident is not null && ident.IsAuthenticated) { un = ident.Name; status = "IsAuthenticated"; } else { status = "User is not Authenticated"; return Ok("Access Denied!"); };

            int existingcontract = await _contractsService.UpdateContracts(contract,un);
            if (existingcontract == 0)
            {
                return BadRequest();
            }
            return Ok(existingcontract);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var context = ControllerContext.HttpContext;
            var ident = context.User.Identity;

            var un = "";
            var status = "";
            if (ident is not null && ident.IsAuthenticated) { un = ident.Name; status = "IsAuthenticated"; } else { status = "User is not Authenticated"; return Ok("Access Denied!"); };

            int existingcontract = await _contractsService.DeleteContracts(id,un);
            if (existingcontract == 0)
            {
                return BadRequest();
            }
            return Ok(existingcontract);
        }
    }
    }
