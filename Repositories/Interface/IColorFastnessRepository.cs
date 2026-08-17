using System.Collections.Generic;
using System.Threading.Tasks;
using FluentResults;
using Qlabs.Models.Entity;

namespace Qlabs.Repositories.Interface
{
    public interface IColorFastnessRepository
    {
        Task<Result<ColorFastness>> CreateAsync(ColorFastness entity);
        Task<IEnumerable<ColorFastness>> GetAllAsync();
        Task<ColorFastness?> GetByIdAsync(int id);
        Task<Result> UpdateAsync(ColorFastness entity);
    }
}