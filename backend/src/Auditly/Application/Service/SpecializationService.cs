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

namespace Application.Services
{
    public class SpecializationService : ISpecializationService
    {
        private readonly ISpecializationRepository _specializationRepository;

        public SpecializationService(ISpecializationRepository specializationRepository)
        {
            _specializationRepository = specializationRepository;
        }

        private static SpecializationResponse ToResponse(Specialization specialization)
        {
            return new SpecializationResponse
            {
                Id = specialization.Id,
                Name = specialization.Name,
                Description = specialization.Description,
                IsDeleted = specialization.IsDeleted,
                CreatedAt = specialization.CreatedAt,
                UpdatedAt = specialization.UpdatedAt,
                DeletedAt = specialization.DeletedAt
            };
        }

        public async Task<IEnumerable<SpecializationResponse?>> GetAllSpecializationsAsync()
        {
            var specializations = await _specializationRepository.GetAllAsync();
            if (specializations is null)
                GlobalExceptionHandler.ThrowNotFound();

            return specializations.Select(ToResponse);
        }

        public async Task<SpecializationResponse?> GetSpecializationByIdAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var specialization = await _specializationRepository.GetByIdAsync(id);
            if (specialization is null)
                GlobalExceptionHandler.ThrowNotFound();

            return ToResponse(specialization);
        }

        public async Task<SpecializationResponse?> CreateSpecializationAsync(CreateSpecializationRequest requestDto)
        {
            if (requestDto is null || string.IsNullOrWhiteSpace(requestDto.Name) || string.IsNullOrWhiteSpace(requestDto.Description))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var existingSpecialization = await _specializationRepository.GetByNameAsync(requestDto.Name);
            if (existingSpecialization is not null)
                GlobalExceptionHandler.ThrowSpecializationNameAlreadyExists();

            var specialization = new Specialization
            {
                Name = requestDto.Name,
                Description = requestDto.Description
            };

            var createdSpecialization = await _specializationRepository.AddAsync(specialization);
            if (createdSpecialization is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(createdSpecialization);
        }

        public async Task<SpecializationResponse?> UpdateSpecializationAsync(int id, UpdateSpecializationRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.Name is null &&
                requestDto.Description is null)
                return null;

            if ((requestDto.Name is not null && string.IsNullOrWhiteSpace(requestDto.Name)) ||
                (requestDto.Description is not null && string.IsNullOrWhiteSpace(requestDto.Description)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var specialization = await _specializationRepository.GetByIdAsync(id);
            if (specialization is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.Name is not null && requestDto.Name != specialization.Name)
            {
                var existing = await _specializationRepository.GetByNameAsync(requestDto.Name);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowSpecializationNameAlreadyExists();

                specialization.Name = requestDto.Name;
            }

            if (requestDto.Description is not null)
                specialization.Description = requestDto.Description;

            var updatedSpecialization = await _specializationRepository.UpdateAsync(specialization);
            if (updatedSpecialization is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(updatedSpecialization);
        }

        public async Task<bool> SoftDeleteSpecializationAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var specialization = await _specializationRepository.GetByIdAsync(id);
            if (specialization is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (specialization.IsDeleted)
                GlobalExceptionHandler.ThrowRecordAlreadyDeleted();

            await _specializationRepository.SoftDeleteAsync(id);

            return true;
        }
    }
}
