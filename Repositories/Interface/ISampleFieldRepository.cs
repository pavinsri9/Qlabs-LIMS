using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface ISampleFieldRepository
    {
        Task<IEnumerable<SampleFieldMaster>> GetAllAsync(bool includeInactive = false);
        Task<SampleFieldMaster?> GetByIdWithCategoriesAsync(int id);
        Task<IEnumerable<SampleFieldMaster>> GetFieldsByCategoryIdAsync(int categoryId);
        Task<bool> ExistsByNameAsync(string fieldName, int? excludeId = null);
        Task<Result<SampleFieldMaster>> CreateAsync(SampleFieldMaster field, List<int>? categoryIds, int userBioId);
        Task<Result> UpdateAsync(SampleFieldMaster field, List<int>? categoryIds, int userBioId);
        Task<Result> SoftDeleteAsync(int id, int userBioId);
        Task<Result> ToggleStatusAsync(int id, bool? isActive, int userBioId);
    }
}

