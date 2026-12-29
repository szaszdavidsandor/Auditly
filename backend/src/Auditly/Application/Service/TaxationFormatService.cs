using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Application.Interface;
using Domain.Interface;
using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Service
{
    public class TaxationFormatService : ITaxationFormatService
    {
        private readonly ITaxationFormatRepository _taxationFormatRepository;

        public TaxationFormatService(ITaxationFormatRepository taxationFormatRepository)
        {
            _taxationFormatRepository = taxationFormatRepository;
        }

        private static TaxationFormatResponse ToResponse(TaxationFormat taxationFormat)
        {
            return new TaxationFormatResponse
            {
                Id = taxationFormat.Id,
                Name = taxationFormat.Name,
                Description = taxationFormat.Description,
                IsDeleted = taxationFormat.IsDeleted,
                CreatedAt = taxationFormat.CreatedAt,
                UpdatedAt = taxationFormat.UpdatedAt,
                DeletedAt = taxationFormat.DeletedAt
            };
        }

        public async Task<IEnumerable<TaxationFormatResponse?>> GetAllTaxationFormatsAsync()
        {
            var taxationFormats = await _taxationFormatRepository.GetAllAsync();
            if (taxationFormats is null)
                GlobalExceptionHandler.ThrowNotFound();

            return taxationFormats.Select(ToResponse);
        }

        public async Task<TaxationFormatResponse?> GetTaxationFormatByIdAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var taxationFormat = await _taxationFormatRepository.GetByIdAsync(id);
            if (taxationFormat is null)
                GlobalExceptionHandler.ThrowNotFound();

            return ToResponse(taxationFormat);
        }

        public async Task<TaxationFormatResponse?> CreateTaxationFormatAsync(CreateTaxationFormatRequest requestDto)
        {
            if (requestDto is null || string.IsNullOrWhiteSpace(requestDto.Name) || string.IsNullOrWhiteSpace(requestDto.Description))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var existingTaxationFormat = await _taxationFormatRepository.GetByNameAsync(requestDto.Name);
            if (existingTaxationFormat is not null)
                GlobalExceptionHandler.ThrowTaxationFormatNameAlreadyExists();

            var taxationFormat = new TaxationFormat
            {
                Name = requestDto.Name,
                Description = requestDto.Description
            };

            var createdTaxationFormat = await _taxationFormatRepository.AddAsync(taxationFormat);
            if (createdTaxationFormat is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(createdTaxationFormat);
        }

        public async Task<TaxationFormatResponse?> UpdateTaxationFormatAsync(int id, UpdateTaxationFormatRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.Name is null &&
                requestDto.Description is null)
                return null;

            if ((requestDto.Name is not null && string.IsNullOrWhiteSpace(requestDto.Name)) ||
                (requestDto.Description is not null && string.IsNullOrWhiteSpace(requestDto.Description)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var taxationFormat = await _taxationFormatRepository.GetByIdAsync(id);
            if (taxationFormat is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.Name is not null && requestDto.Name != taxationFormat.Name)
            {
                var existing = await _taxationFormatRepository.GetByNameAsync(requestDto.Name);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowTaxationFormatNameAlreadyExists();

                taxationFormat.Name = requestDto.Name;
            }

            if (requestDto.Description is not null)
                taxationFormat.Description = requestDto.Description;

            var updatedTaxationFormat = await _taxationFormatRepository.UpdateAsync(taxationFormat);
            if (updatedTaxationFormat is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(updatedTaxationFormat);
        }

        public async Task<bool> SoftDeleteTaxationFormatAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var taxationFormat = await _taxationFormatRepository.GetByIdAsync(id);
            if (taxationFormat is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (taxationFormat.IsDeleted)
                GlobalExceptionHandler.ThrowRecordAlreadyDeleted();

            await _taxationFormatRepository.SoftDeleteAsync(id);

            return true;
        }
    }
}
