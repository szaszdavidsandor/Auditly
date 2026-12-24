using Application.DTO.Request;
using Application.DTO.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationResponse?>> GetAllLocationsAsync();
        Task<LocationResponse?> GetLocationByIdAsync(int id);
        Task<LocationResponse?> CreateLocationAsync(CreateLocationRequest requestDto);
        Task<LocationResponse?> UpdateLocationAsync(int id, UpdateLocationRequest requestDto);
        Task<bool> SoftDeleteLocationAsync(int id);
    }
}
