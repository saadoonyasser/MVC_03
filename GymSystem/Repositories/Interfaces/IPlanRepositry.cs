using GymSystem.Entities;

namespace GymSystem.Repositories.Interfaces
{
    public interface IPlanRepositry
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
