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
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        private static LocationResponse ToResponse(Location location)
        {
            return new LocationResponse
            {
                Id = location.Id,
                City = location.City,
                ZipCode = location.ZipCode,
                Address = location.Address,
                CreatedAt = location.CreatedAt
            };
        }

        public async Task<IEnumerable<LocationResponse?>> GetAllLocationsAsync()
        {
            var locations = await _locationRepository.GetAllAsync();
            if (locations is null)
                GlobalExceptionHandler.ThrowNotFound();

            return locations.Select(ToResponse);
        }

        public async Task<LocationResponse?> GetLocationByIdAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var location = await _locationRepository.GetByIdAsync(id);
            if (location is null)
                GlobalExceptionHandler.ThrowNotFound();

            return ToResponse(location);
        }

        public async Task<LocationResponse?> CreateLocationAsync(CreateLocationRequest requestDto)
        {
            if (requestDto is null
                || string.IsNullOrWhiteSpace(requestDto.City)
                || string.IsNullOrWhiteSpace(requestDto.ZipCode)
                || string.IsNullOrWhiteSpace(requestDto.Address))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var location = new Location
            {
                City = requestDto.City,
                ZipCode = requestDto.ZipCode,
                Address = requestDto.Address
            };

            var createdLocation = await _locationRepository.AddAsync(location);
            if (createdLocation is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(createdLocation);
        }

        public async Task<LocationResponse?> UpdateLocationAsync(int id, UpdateLocationRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.City is null &&
                requestDto.ZipCode is null &&
                requestDto.Address is null)
                return null;

            if ((requestDto.City is not null && string.IsNullOrWhiteSpace(requestDto.City)) ||
                (requestDto.ZipCode is not null && string.IsNullOrWhiteSpace(requestDto.ZipCode)) ||
                (requestDto.Address is not null && string.IsNullOrWhiteSpace(requestDto.Address)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var location = await _locationRepository.GetByIdAsync(id);
            if (location is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.City is not null)
                location.City = requestDto.City;

            if (requestDto.ZipCode is not null)
                location.ZipCode = requestDto.ZipCode;

            if (requestDto.Address is not null)
                location.Address = requestDto.Address;

            location.UpdatedAt = DateTime.UtcNow;

            var updatedLocation = await _locationRepository.UpdateAsync(location);
            if (updatedLocation is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(updatedLocation);
        }

        public async Task<bool> SoftDeleteLocationAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var location = await _locationRepository.GetByIdAsync(id);
            if (location is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (location.DeletedAt is not null)
                GlobalExceptionHandler.ThrowRecordAlreadyDeleted();

            await _locationRepository.SoftDeleteAsync(id);

            return true;
        }
    }
}
