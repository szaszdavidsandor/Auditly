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
        private readonly IPasswordHasher _passwordHasher;

        public EntrepreneurService(IEntrepreneurRepository entrepreneurRepository, IPasswordHasher passwordHasher)
        {
            _entrepreneurRepository = entrepreneurRepository;
            _passwordHasher = passwordHasher;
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
                CreatedAt = entrepreneurs.User.CreatedAt,
                UpdatedAt = entrepreneurs.User.UpdatedAt,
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
                CreatedAt = entrepreneur.User.CreatedAt,
                UpdatedAt = entrepreneur.User.UpdatedAt,
            };
        }

        public async Task<EntrepreneurResponse?> CreateEntrepreneurAsync(CreateEntrepreneurRequest requestDto)
        {
            if (string.IsNullOrWhiteSpace(requestDto.CompanyName)
                || string.IsNullOrWhiteSpace(requestDto.TaxNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            //ide kellenek majd az adószám alapú kereső és szürő metódusok

            var entrepreneur = new Entrepreneur
            {
                CompanyName = requestDto.CompanyName,
                TaxNumber = requestDto.TaxNumber,
            };

            var createdEntrepreneur = await _entrepreneurRepository.AddAsync(entrepreneur);
            if (createdEntrepreneur is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return new EntrepreneurResponse
            {
                Id = entrepreneur.Id,
                UserId = entrepreneur.UserId,
                CompanyName = entrepreneur.CompanyName,
                LocationId = entrepreneur.LocationId,
                SpecializationId = entrepreneur.SpecializationId,
                CreatedAt = entrepreneur.User.CreatedAt,
                UpdatedAt = entrepreneur.User.UpdatedAt,
            };
        }

        public async Task<EntrepreneurResponse?> UpdateEntrepreneurAsync(int id, UpdateEntrepreneurRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.CompanyName is null)
                return null;

            if ((requestDto.CompanyName is not null && string.IsNullOrWhiteSpace(requestDto.CompanyName)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var entrepreneur = await _entrepreneurRepository.GetByIdAsync(id);
            if (entrepreneur is null)
                GlobalExceptionHandler.ThrowNotFound();

            entrepreneur.CompanyName = requestDto.CompanyName!;

            var updatedEntrepreneur = await _entrepreneurRepository.UpdateAsync(entrepreneur);

            return new EntrepreneurResponse
            {
                Id = entrepreneur.Id,
                UserId = entrepreneur.UserId,
                CompanyName = entrepreneur.CompanyName,
                LocationId = entrepreneur.LocationId,
                SpecializationId = entrepreneur.SpecializationId,
                CreatedAt = entrepreneur.User.CreatedAt,
                UpdatedAt = entrepreneur.User.UpdatedAt,
            };
        }

        public async Task<bool> SoftDeleteEntrepreneurAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var entrepreneur = await _entrepreneurRepository.GetByIdAsync(id);
            if (entrepreneur is null)
                GlobalExceptionHandler.ThrowNotFound();

            return await _entrepreneurRepository.SoftDeleteAsync(id);
        }
    }
}
