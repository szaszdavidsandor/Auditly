using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Application.Interface;
using Domain.Enum;
using Domain.Interface;
using Domain.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class EntrepreneurService : IEntrepreneurService
    {
        private readonly IEntrepreneurRepository _entrepreneurRepository;

        private readonly IUserRepository _userRepository;

        public EntrepreneurService(IEntrepreneurRepository entrepreneurRepository, IUserRepository userRepository)
        {
            _entrepreneurRepository = entrepreneurRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<EntrepreneurResponse?>> GetAllEntrepreneursAsync()
        {
            var entrepreneurs = await _entrepreneurRepository.GetAllAsync();
            if (entrepreneurs is null)
                GlobalExceptionHandler.ThrowNotFound();

            return entrepreneurs.Select(entrepreneurs => new EntrepreneurResponse
            {
                Id = entrepreneurs.Id,
                UserId = entrepreneurs.UserId,
                CompanyName = entrepreneurs.CompanyName,
                LocationId = entrepreneurs.LocationId,
                SpecializationId = entrepreneurs.SpecializationId,
                CreatedAt = entrepreneurs.CreatedAt,
                UpdatedAt = entrepreneurs.UpdatedAt,
            });
        }

        public async Task<EntrepreneurResponse?> GetEntrepreneurByIdAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var entrepreneur = await _entrepreneurRepository.GetByIdAsync(id);
            if (entrepreneur is null)
                GlobalExceptionHandler.ThrowNotFound();

            return new EntrepreneurResponse
            {
                Id = entrepreneur.Id,
                UserId = entrepreneur.UserId,
                CompanyName = entrepreneur.CompanyName,
                LocationId = entrepreneur.LocationId,
                SpecializationId = entrepreneur.SpecializationId,
                CreatedAt = entrepreneur.CreatedAt,
                UpdatedAt = entrepreneur.UpdatedAt,
            };
        }

        public bool IsValidTaxNumber(string taxNumber)
        {
            if(string.IsNullOrWhiteSpace(taxNumber))
                return false;

            int[] TaxNumberWeights = { 9, 7, 3, 1, 9, 7, 3 };

            int[] VatCodes = { 1, 2, 3, 4, 5, 9 };

            int[] CountyCodes = { 01, 02, 03, 04, 05, 06, 07, 08, 09, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
                21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40,
                41, 42, 43, 44, 51};

            string value = taxNumber.Trim();
            if (value.Length != 13 || value[8] != '-' || value[10] != '-')
                return false;

            int[] userRegistrationNumber = new int[8];

            for (int i = 0; i < 8; i++)
            {
                char c = value[i];
                if (c >= '0' && c <= '9')
                    userRegistrationNumber[i] = int.Parse(c.ToString());
                else
                    return false;
            }

            
            int sum = 0;
            for (int i = 0; i < 7; i++)
                sum += userRegistrationNumber[i] * TaxNumberWeights[i];

            if (userRegistrationNumber[7] != (10 - sum % 10) % 10)
                return false;


            if (!(value[9] >= '0' && value[9] <= '9'))
                return false;

            int vatCode = int.Parse(value[9].ToString());
            if (!VatCodes.Contains(vatCode))
                return false;


            if (vatCode == 5 &&
                (userRegistrationNumber[0] != 1 ||
                userRegistrationNumber[1] != 7 ||
                userRegistrationNumber[2] != 7))
                return false;


            if(!(value[11] >= '0' && value[11] <= '9') ||
                !(value[12] >= '0' && value[12] <= '9'))
                return false;

            int CountyCode = int.Parse(value[11].ToString() + value[12].ToString());

            if (!CountyCodes.Contains(CountyCode))
                return false;

            return true;
        }

        public async Task<EntrepreneurResponse?> CreateEntrepreneurAsync(CreateEntrepreneurRequest requestDto)
        {
            if (string.IsNullOrWhiteSpace(requestDto.CompanyName)
                || string.IsNullOrWhiteSpace(requestDto.TaxNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (!IsValidTaxNumber(requestDto.TaxNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            if(await _entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber) is not null)
                GlobalExceptionHandler.ThrowTaxNumberAlreadyExists();

            if (await _entrepreneurRepository.GetByCompanyNameAsync(requestDto.CompanyName) is not null)
                GlobalExceptionHandler.ThrowCompanyNameAlreadyExists();

            if (requestDto.UserId <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (await _userRepository.GetByIdAsync(requestDto.UserId) is null)
                GlobalExceptionHandler.ThrowNotFound();

            var entrepreneur = new Entrepreneur
            {
                UserId = requestDto.UserId,
                CompanyName = requestDto.CompanyName,
                TaxNumber = requestDto.TaxNumber,
            };

            var createdEntrepreneur = await _entrepreneurRepository.AddAsync(entrepreneur);
            if (createdEntrepreneur is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return new EntrepreneurResponse
            {
                Id = createdEntrepreneur.Id,
                UserId = createdEntrepreneur.UserId,
                CompanyName = createdEntrepreneur.CompanyName,
                LocationId = createdEntrepreneur.LocationId,
                SpecializationId = createdEntrepreneur.SpecializationId,
                CreatedAt = createdEntrepreneur.CreatedAt,
                UpdatedAt = createdEntrepreneur.UpdatedAt,
            };
        }

        public async Task<EntrepreneurResponse?> UpdateEntrepreneurAsync(int id, UpdateEntrepreneurRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.CompanyName is null &&
                requestDto.TaxNumber is null)
                return null;

            if ((requestDto.CompanyName is not null && string.IsNullOrWhiteSpace(requestDto.CompanyName)) ||
                (requestDto.TaxNumber is not null && string.IsNullOrWhiteSpace(requestDto.TaxNumber)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.TaxNumber is not null && !IsValidTaxNumber(requestDto.TaxNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var entrepreneur = await _entrepreneurRepository.GetByIdAsync(id);
            if (entrepreneur is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.TaxNumber is not null && requestDto.TaxNumber != entrepreneur.TaxNumber)
            {
                var existing = await _entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowTaxNumberAlreadyExists();

                entrepreneur.TaxNumber = requestDto.TaxNumber;
            }

            if (requestDto.CompanyName is not null && requestDto.CompanyName != entrepreneur.CompanyName)
            {
                var existing = await _entrepreneurRepository.GetByCompanyNameAsync(requestDto.CompanyName);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowCompanyNameAlreadyExists();

                entrepreneur.CompanyName = requestDto.CompanyName;
            }

            entrepreneur.UpdatedAt = DateTime.UtcNow;

            var updatedEntrepreneur = await _entrepreneurRepository.UpdateAsync(entrepreneur);
            if (updatedEntrepreneur is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return new EntrepreneurResponse
            {
                Id = updatedEntrepreneur.Id,
                UserId = updatedEntrepreneur.UserId,
                CompanyName = updatedEntrepreneur.CompanyName,
                LocationId = updatedEntrepreneur.LocationId,
                SpecializationId = updatedEntrepreneur.SpecializationId,
                CreatedAt = updatedEntrepreneur.CreatedAt,
                UpdatedAt = updatedEntrepreneur.UpdatedAt,
            };
        }

        public async Task<bool> SoftDeleteEntrepreneurAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var entrepreneur = await _entrepreneurRepository.GetByIdAsync(id);
            if (entrepreneur is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (entrepreneur.IsDeleted)
                GlobalExceptionHandler.ThrowRecordAlreadyDeleted();

            await _entrepreneurRepository.SoftDeleteAsync(id);

            return true;
        }
    }
}
