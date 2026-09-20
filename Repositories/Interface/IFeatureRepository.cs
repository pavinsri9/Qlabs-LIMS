using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.DTOs.FeatureDto;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IFeatureRepository
    {
        Task<Result<Feature>> AddAsync(Feature feature);
        Task<Feature?> GetByIdAsync(int id);
        Task<Feature?> GetByCodeAsync(string code);
        Task<IEnumerable<Feature>> GetAllAsync(FeatureFilterDto? filter = null);
        Task<List<Feature>> GetAllActiveAsync();
        Task<List<Feature>> GetAllActiveWithPermissionTypesAsync();
        Task<bool> HasChildrenAsync(int id);
        Task<bool> ExistsCodeAsync(string code, int? excludeId = null);
        Task<Result> UpdateAsync(Feature feature);
    }
}
