using Domain.DTO;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public interface IContractService
    {
        Task<List<Contracts>> GetAllContracts();

        Task<Contracts> GetByIdContracts(int id);

        Task<ContractForm> CreateContracts(ContractForm contracts, string username);

        Task<int> UpdateContracts(ContractForm contracts, string username);

        Task<int> DeleteContracts(int id, string username);
    }
}
