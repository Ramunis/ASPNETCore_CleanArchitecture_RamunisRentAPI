using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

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

            if (owner == null || owner.Owner != user) { return 0; }
       

            return await _dbContext.Contracts.Where(model => model.Id == id).ExecuteDeleteAsync();
        }


        public async Task<List<Contracts>> GetAllContracts()
        {
            //return await _dbContext.Contracts.ToListAsync();

            var contracts = from contract in _dbContext.Contracts
                            join district in _dbContext.Districts on contract.DistrictId equals district.Id
                            join servic in _dbContext.Servics on contract.ServicId equals servic.Id
                            join owner in _dbContext.UserProfiles on contract.OwnerId equals owner.Id
                            select new
                            {
                                id = contract.Id,
                                dat = contract.Dat,
                                districtId = contract.DistrictId,
                                district = district,
                                servicId = contract.ServicId,
                                servic = servic,
                                ownerId = contract.OwnerId,
                                owner = owner,                
                                adres = contract.Adres,
                                sq = contract.Sq,
                                level = contract.level,
                                term = contract.Term,
                                price = contract.Price,
                                img = contract.Img
                            };     

            List<Contracts> joincontracts = new List<Contracts>();

            foreach (var item in contracts)
            {
                Contracts el = new Contracts { Id = item.id, Dat = item.dat,
                    DistrictId = item.districtId,
                    District = item.district,
                   ServicId=item.servicId,Servic = item.servic,
                    OwnerId = item.ownerId,
                    Owner = item.owner, Adres = item.adres, Sq = item.sq, level = item.level, Price = item.price, Img = item.img };
                joincontracts.Add(el);
            }

            return joincontracts;

        }

        public async Task<Contracts> GetContractById(int id)
        {

            var contracts = from contract in _dbContext.Contracts
                            where contract.Id == id
                            join district in _dbContext.Districts on contract.DistrictId equals district.Id
                            join servic in _dbContext.Servics on contract.ServicId equals servic.Id
                            join owner in _dbContext.UserProfiles on contract.OwnerId equals owner.Id
                            select new
                            {
                                id = contract.Id,
                                dat = contract.Dat,
                                districtId = contract.DistrictId,
                                district = district,
                                servicId = contract.ServicId,
                                servic = servic,
                                ownerId = contract.OwnerId,
                                owner = owner,
                                adres = contract.Adres,
                                sq = contract.Sq,
                                level = contract.level,
                                term = contract.Term,
                                price = contract.Price,
                                img = contract.Img
                            };

            //return await _dbContext.Contracts.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

            List<Contracts> joincontracts = new List<Contracts>();

            foreach (var item in contracts)
            {
                Contracts el = new Contracts
                {
                    Id = item.id,
                    Dat = item.dat,
                    DistrictId = item.districtId,
                    District = item.district,
                    ServicId = item.servicId,
                    Servic = item.servic,
                    OwnerId = item.ownerId,
                    Owner = item.owner,
                    Adres = item.adres,
                    Sq = item.sq,
                    level = item.level,
                    Price = item.price,
                    Img = item.img
                };
                joincontracts.Add(el);
            }

            return joincontracts[0];
        }

        public async Task<int> UpdateContract(ContractForm contract, string username)
        {
            UserProfile? user = _dbContext.UserProfiles.FirstOrDefault(p => p.Username == username);

            var owner = _dbContext.Contracts.FirstOrDefault(model => model.Owner == user);

            if (owner == null || owner.Owner != user) { return 0; }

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
