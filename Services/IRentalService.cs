using TP2.Models;

namespace TP2.Services
{
    public interface IRentalService
    {
        Task<List<RentalHistoryVm>> GetRentalHistoryAsync(
            int customerId);
    }
}