using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IWashCareInstructionRepository
    {
        Task<Result<WashCareInstruction>> CreateAsync(WashCareInstruction entity);
        Task<IEnumerable<WashCareInstruction>> GetAllAsync();
        Task<IEnumerable<WashCareInstruction>> GetDropdownAsync(int? groupId = null);
        Task<WashCareInstruction?> GetByIdAsync(int id);
        Task<Result> UpdateAsync(WashCareInstruction entity);
    }
}
