using Application.DTO.Request;
using Application.DTO.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ITaxationFormatService
    {
        Task<IEnumerable<TaxationFormatResponse?>> GetAllTaxationFormatsAsync();
        Task<TaxationFormatResponse?> GetTaxationFormatByIdAsync(int id);
        Task<TaxationFormatResponse?> CreateTaxationFormatAsync(CreateTaxationFormatRequest requestDto);
        Task<TaxationFormatResponse?> UpdateTaxationFormatAsync(int id, UpdateTaxationFormatRequest requestDto);
        Task<bool> SoftDeleteTaxationFormatAsync(int id);
    }
}
