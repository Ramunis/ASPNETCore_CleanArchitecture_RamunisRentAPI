using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly ApplicationContext _dbContext;

        public UserProfileRepository(ApplicationContext DBContext)
        {
            _dbContext = DBContext;
        }
        public async Task<UserProfile> Add(UserProfile user)
        {
            await _dbContext.UserProfiles.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<UserProfile> GetUserByEmail(string email)
        {
            return await _dbContext.UserProfiles.FirstOrDefaultAsync(p => p.Username == email);
        }

        public async Task<UserProfile> GetMyProfile(string email)
        {
            return await _dbContext.UserProfiles.FirstOrDefaultAsync(p => p.Username == email);
        }
    }
}
