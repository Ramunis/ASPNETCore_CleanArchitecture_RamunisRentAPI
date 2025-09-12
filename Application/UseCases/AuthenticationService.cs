using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;


        public AuthenticationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;

        }

        public LoginResult Login(string username, string password)
        {
            //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var person = _userRepository.GetUserByCredentials(username, password);
            if (person.Result == null)
            {
                return new LoginResult("Wrong login or password", "");
            }

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, username) };


            // создаем JWT-токен
            var jwt = new JwtSecurityToken(
                    issuer: AuthOptions.ISSUER,
                    audience: AuthOptions.AUDIENCE,
                    claims: claims,
                    expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(2)),
                    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes("mysupersecret_secretsecretsecretkey!123")), SecurityAlgorithms.HmacSha256));
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

            return new LoginResult(username, encodedJwt);
        }


        public RegResult Register(string username, string password)
        {
            var person = _userRepository.GetUserByEmail(username);
            if (person.Result != null)
            {
                return new RegResult(person.Result.Username, "User already exist!");
            }

            //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);


            User user1 = new User { Username = username, Password = password };
            //db.Users.AddRange(user1);

            _userRepository.Add(user1);

            var response = new
            {
                status = "Success",
                username = username
            };

            return new RegResult(username, "Success");
        }

       
    }
}
