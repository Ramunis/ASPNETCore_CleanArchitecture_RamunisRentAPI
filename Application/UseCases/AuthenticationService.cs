using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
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
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUserRepository _userRepository;
        private readonly IUserProfileRepository _userprofileRepository;
        private readonly ITimeService _timeRepository;



        public AuthenticationService(IUserRepository userRepository, IUserProfileRepository userprofileRepository,IJwtTokenGenerator jwtTokenGenerator, ITimeService timeRepository)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _userRepository = userRepository;
            _userprofileRepository = userprofileRepository;
            _timeRepository = timeRepository;
        }

        public UserdataResult GetData(string username)
        {
            var profile = _userprofileRepository.GetMyProfile(username);

            return new UserdataResult(profile.Result.Username, profile.Result.Name, profile.Result.Surname, profile.Result.City, profile.Result.Email, profile.Result.Phone, profile.Result.Dat);
        }

        public LoginResult Login(string username, string password)
        {
            //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var person = _userRepository.GetUserByCredentials(username, password);
            if (person.Result == null)
            {
                return new LoginResult("Wrong login or password", "");
            }

            // создаем JWT-токен
            
            var token = _jwtTokenGenerator.GenerateToken(username);

            return new LoginResult(username, token);
        }


        public RegResult Register(string username, string password, string name, string surname, string city, string email, string phone, string dat)
        {
            var person = _userRepository.GetUserByEmail(username);
            if (person.Result != null)
            {
                return new RegResult(person.Result.Username, "User already exist!");
            }

            //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var now = _timeRepository.GetTime();


            User user1 = new User { Username = username, Password = password };
            //db.Users.AddRange(user1);

            UserProfile profile1 = new UserProfile { Username = username, Surname = surname, Name = name, City = city, Email = email, Phone = phone, Dat = now, User = user1 };
            //db.UserProfiles.AddRange(profile1);

            _userRepository.Add(user1);
            _userprofileRepository.Add(profile1);

            return new RegResult(username, "Success");
        }

       
    }
}
