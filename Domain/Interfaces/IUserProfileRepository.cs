using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUserProfileRepository
    {
        Task<UserProfile> Add(UserProfile userProfile);

        Task<UserProfile> GetUserByEmail(string email);

        Task<UserProfile> GetMyProfile(string email);

    }
}
