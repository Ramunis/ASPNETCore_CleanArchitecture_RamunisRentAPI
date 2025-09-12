using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ContractsRepository : IContractsRepository
    {
        private readonly ApplicationContext _dbContext;


        public ContractsRepository(ApplicationContext DBContext)
        {
            _dbContext = DBContext;
        }

        public async Task<ContractForm> CreateContract(ContractForm contract, string username)
        {
            UserProfile? user = _dbContext.UserProfiles.FirstOrDefault(p => p.Username == username);

            Servics? servic = _dbContext.Servics.FirstOrDefault(p => p.Id == contract.ServicId);

            Districts? district = _dbContext.Districts.FirstOrDefault(p => p.Id == contract.DistrictId);


            Contracts contract1 = new Contracts { Dat = contract.Dat, District = district, Servic = servic, Owner = user, Adres = contract.Adres, Sq = contract.Sq, level = contract.level, Term = contract.Term, Price = contract.Price, Img = contract.Img };

            await _dbContext.Contracts.AddAsync(contract1);
            await _dbContext.SaveChangesAsync();
            return contract;
        }

        public async Task<int> DeleteContract(int id, string username)
        {
            UserProfile? user = _dbContext.UserProfiles.FirstOrDefault(p => p.Username == username);

            var owner = _dbContext.Contracts.FirstOrDefault(model => model.Owner == user);

            if (owner.Owner != user) { return 0; }
       

            return await _dbContext.Contracts.Where(model => model.Id == id).ExecuteDeleteAsync();
        }

        public async Task<List<Contracts>> GetAllContracts()
        {
            return await _dbContext.Contracts.ToListAsync();
        }

        public async Task<Contracts> GetContractById(int id)
        {

            return await _dbContext.Contracts.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<int> UpdateContract(ContractForm contract, string username)
        {
            UserProfile? user = _dbContext.UserProfiles.FirstOrDefault(p => p.Username == username);

            var owner = _dbContext.Contracts.FirstOrDefault(model => model.Owner == user);

            if (owner.Owner != user) { return 0; }

            return await _dbContext.Contracts.Where(model => model.Id == contract.Id).ExecuteUpdateAsync(setters => setters
            .SetProperty(m => m.Adres, contract.Adres)
            .SetProperty(m => m.Sq, contract.Sq)
            .SetProperty(m => m.level, contract.level)
            .SetProperty(m => m.Term, contract.Term)
            .SetProperty(m => m.Price, contract.Price)
            .SetProperty(m => m.Img, contract.Img));
        }

    }
}
