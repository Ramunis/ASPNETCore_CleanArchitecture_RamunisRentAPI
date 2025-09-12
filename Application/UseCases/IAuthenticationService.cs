using Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public interface IAuthenticationService
    {
        RegResult Register(string username, string password);

        LoginResult Login(string username, string password);
    }
}
