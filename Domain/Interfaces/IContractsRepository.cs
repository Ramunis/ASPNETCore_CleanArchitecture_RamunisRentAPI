using Domain.DTO;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IContractsRepository
    {
        Task<List<Contracts>> GetAllContracts();

        Task<Contracts> GetContractById(int id);

        Task<ContractForm> CreateContract(ContractForm contract, string username);

        Task<int> UpdateContract(ContractForm contract, string username);

        Task<int> DeleteContract(int id, string username);
    }
}
