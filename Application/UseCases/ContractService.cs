using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public class ContractService : IContractService
    {
        private readonly IContractsRepository _contractsRepository;
        public ContractService(IContractsRepository contractsRepository)
        {
            _contractsRepository = contractsRepository;
        }
        public async Task<ContractForm> CreateContracts(ContractForm contract, string username)
        {
            return await _contractsRepository.CreateContract(contract, username);
        }

        public async Task<int> DeleteContracts(int id, string username)
        {
            return await _contractsRepository.DeleteContract(id, username);
        }

        public async Task<List<Contracts>> GetAllContracts()
        {
            return await _contractsRepository.GetAllContracts();
        }

        public async Task<Contracts> GetByIdContracts(int id)
        {
            return await _contractsRepository.GetContractById(id);
        }

        public async Task<int> UpdateContracts(ContractForm contracts, string username)
        {
            return await _contractsRepository.UpdateContract(contracts, username);
        }
    }
}
