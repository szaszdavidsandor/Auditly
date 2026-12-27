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
    public class AccountantService : IAccountantService
    {
        private readonly IAccountantRepository _accountantRepository;

        private readonly IUserRepository _userRepository;

        public AccountantService(IAccountantRepository accountantRepository, IUserRepository userRepository)
        {
            _accountantRepository = accountantRepository;
            _userRepository = userRepository;
        }

        private static AccountantResponse ToResponse(Accountant accountant)
        {
            return new AccountantResponse
            {
                Id = accountant.Id,
                UserId = accountant.UserId,
                CompanyName = accountant.CompanyName,
                RegistrationNumber = accountant.RegistrationNumber,
                SpecializationId = accountant.SpecializationId,
                CreatedAt = accountant.CreatedAt,
                UpdatedAt = accountant.UpdatedAt,
            };
        }

        public async Task<IEnumerable<AccountantResponse?>> GetAllAccountantsAsync()
        {
            var accountants = await _accountantRepository.GetAllAsync();
            if (accountants is null)
                GlobalExceptionHandler.ThrowNotFound();

            return accountants.Select(ToResponse);
        }

        public async Task<AccountantResponse?> GetAccountantByIdAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var accountant = await _accountantRepository.GetByIdAsync(id);
            if (accountant is null)
                GlobalExceptionHandler.ThrowNotFound();

            return ToResponse(accountant);
        }

        public bool IsValidRegistrationNumber(string registrationNumber)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
                return false;

            string value = registrationNumber.Trim();

            if (value.Length < 1 || value.Length > 14)
                return false;

            foreach (char c in value)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }

        public async Task<AccountantResponse?> CreateAccountantAsync(CreateAccountantRequest requestDto)
        {
            if (requestDto is null
                || string.IsNullOrWhiteSpace(requestDto.CompanyName)
                || string.IsNullOrWhiteSpace(requestDto.RegistrationNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (!IsValidRegistrationNumber(requestDto.RegistrationNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            requestDto.RegistrationNumber = requestDto.RegistrationNumber.Trim();

            if (await _accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber) is not null)
                GlobalExceptionHandler.ThrowRegistrationNumberAlreadyExists();

            if (await _accountantRepository.GetByCompanyNameAsync(requestDto.CompanyName) is not null)
                GlobalExceptionHandler.ThrowCompanyNameAlreadyExists();

            if (requestDto.UserId <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (await _userRepository.GetByIdAsync(requestDto.UserId) is null)
                GlobalExceptionHandler.ThrowNotFound();

            var accountant = new Accountant
            {
                UserId = requestDto.UserId,
                CompanyName = requestDto.CompanyName,
                RegistrationNumber = requestDto.RegistrationNumber,
                SpecializationId = requestDto.SpecializationId,
            };

            var createdAccountant = await _accountantRepository.AddAsync(accountant);
            if (createdAccountant is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(createdAccountant);
        }

        public async Task<AccountantResponse?> UpdateAccountantAsync(int id, UpdateAccountantRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.CompanyName is null &&
                requestDto.RegistrationNumber is null)
                return null;

            if ((requestDto.CompanyName is not null && string.IsNullOrWhiteSpace(requestDto.CompanyName)) ||
                (requestDto.RegistrationNumber is not null && string.IsNullOrWhiteSpace(requestDto.RegistrationNumber)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.RegistrationNumber is not null && !IsValidRegistrationNumber(requestDto.RegistrationNumber))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var accountant = await _accountantRepository.GetByIdAsync(id);
            if (accountant is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.RegistrationNumber is not null)
                requestDto.RegistrationNumber = requestDto.RegistrationNumber.Trim();

            if (requestDto.RegistrationNumber is not null && requestDto.RegistrationNumber != accountant.RegistrationNumber)
            {
                var existing = await _accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowRegistrationNumberAlreadyExists();

                accountant.RegistrationNumber = requestDto.RegistrationNumber;
            }

            if (requestDto.CompanyName is not null && requestDto.CompanyName != accountant.CompanyName)
            {
                var existing = await _accountantRepository.GetByCompanyNameAsync(requestDto.CompanyName);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowCompanyNameAlreadyExists();

                accountant.CompanyName = requestDto.CompanyName;
            }

            var updatedAccountant = await _accountantRepository.UpdateAsync(accountant);
            if (updatedAccountant is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(updatedAccountant);
        }

        public async Task<bool> SoftDeleteAccountantAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var accountant = await _accountantRepository.GetByIdAsync(id);
            if (accountant is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (accountant.IsDeleted)
                GlobalExceptionHandler.ThrowRecordAlreadyDeleted();

            await _accountantRepository.SoftDeleteAsync(id);

            return true;
        }
    }
}
