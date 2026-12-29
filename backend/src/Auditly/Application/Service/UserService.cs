using Domain.Interface;
using Application.Interface;
using Domain.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTO;
using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Domain.Enum;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IEntrepreneurService _entrepreneurService;
        private readonly IAccountantService _accountantService;
        private readonly ITransactionManager _transactionManager;
        private readonly ILocationService _locationService;
        private readonly ISpecializationService _specializationService;
        private readonly ITaxationFormatService _taxationFormatService;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IEntrepreneurService entrepreneurService,
            IAccountantService accountantService,
            ITransactionManager transactionManager,
            ILocationService locationService,
            ISpecializationService specializationService,
            ITaxationFormatService taxationFormatService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _entrepreneurService = entrepreneurService;
            _accountantService = accountantService;
            _transactionManager = transactionManager;
            _locationService = locationService;
            _specializationService = specializationService;
            _taxationFormatService = taxationFormatService;
        }

        private static UserResponse ToResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<IEnumerable<UserResponse?>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            if (users is null)
                GlobalExceptionHandler.ThrowNotFound();

            return users.Select(ToResponse);
        }

        public async Task<UserResponse?> GetUserByIdAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                GlobalExceptionHandler.ThrowNotFound();

            return ToResponse(user);
        }

        public async Task<UserResponse?> CreateUserAsync(CreateUserRequest requestDto, Role role)
        {
            if (requestDto is null ||
                string.IsNullOrWhiteSpace(requestDto.FullName)
                || string.IsNullOrWhiteSpace(requestDto.Email)
                || string.IsNullOrWhiteSpace(requestDto.Phone)
                || string.IsNullOrWhiteSpace(requestDto.Password))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var existingUser = await _userRepository.GetByEmailAsync(requestDto.Email);
            if (existingUser is not null)
                GlobalExceptionHandler.ThrowEmailAlreadyExists();

            var (hash, salt) = _passwordHasher.Hash(requestDto.Password);

            var user = new User
            {
                FullName = requestDto.FullName,
                Email = requestDto.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Phone = requestDto.Phone,
                Role = role
            };

            var createdUser = await _userRepository.AddAsync(user);
            if (createdUser is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(createdUser);
        }

        public async Task<UserResponse?> UpdateUserAsync(int id, UpdateUserRequest requestDto)
        {
            if (id <= 0 || requestDto is null)
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (requestDto.FullName is null &&
                requestDto.Email is null &&
                requestDto.Phone is null &&
                requestDto.Password is null)
                return null;

            if ((requestDto.FullName is not null && string.IsNullOrWhiteSpace(requestDto.FullName)) ||
                (requestDto.Email is not null && string.IsNullOrWhiteSpace(requestDto.Email)) ||
                (requestDto.Phone is not null && string.IsNullOrWhiteSpace(requestDto.Phone)) ||
                (requestDto.Password is not null && string.IsNullOrWhiteSpace(requestDto.Password)))
                GlobalExceptionHandler.ThrowInvalidArgument();

            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.Email is not null && requestDto.Email != user.Email)
            {
                var existing = await _userRepository.GetByEmailAsync(requestDto.Email);
                if (existing is not null)
                    GlobalExceptionHandler.ThrowEmailAlreadyExists();

                user.Email = requestDto.Email;
            }

            if (requestDto.FullName is not null && requestDto.FullName != user.FullName)
                user.FullName = requestDto.FullName;

            if (requestDto.Phone is not null && requestDto.Phone != user.Phone)
                user.Phone = requestDto.Phone;

            if (requestDto.Password is not null)
            {
                var (hash, salt) = _passwordHasher.Hash(requestDto.Password);
                user.PasswordHash = hash;
                user.PasswordSalt = salt;
            }

            var updatedUser = await _userRepository.UpdateAsync(user);
            if (updatedUser is null)
                GlobalExceptionHandler.ThrowInvalidOperation();

            return ToResponse(updatedUser);
        }

        public async Task<bool> SoftDeleteUserAsync(int id)
        {
            if (id <= 0)
                GlobalExceptionHandler.ThrowInvalidArgument();

            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (user.IsDeleted)
                GlobalExceptionHandler.ThrowRecordAlreadyDeleted();

            await _userRepository.SoftDeleteAsync(id);

            return true;
        }

        public async Task<RegistrationResponse> RegistrationAsync(RegistrationRequest requestDto)
        {
            if (requestDto is null || requestDto.User is null ||
                (requestDto.Entrepreneur is null && requestDto.Accountant is null) ||
                (requestDto.Entrepreneur is not null && requestDto.Accountant is not null) ||
                (requestDto.Location is not null && requestDto.Entrepreneur is null) ||
                (requestDto.Location is not null && requestDto.Entrepreneur?.LocationId is not null) ||
                (requestDto.TaxationFormat is not null && requestDto.Entrepreneur is null) ||
                (requestDto.TaxationFormat is not null && requestDto.Entrepreneur?.TaxationFormatId is not null) ||
                (requestDto.Specialization is not null && requestDto.Accountant is null) ||
                (requestDto.Specialization is not null && requestDto.Accountant?.SpecializationId is not null))
                throw GlobalExceptionHandler.ThrowInvalidArgument();

            await _transactionManager.BeginAsync();

            try
            {
                if (requestDto.Entrepreneur is not null)
                {
                    LocationResponse? location = null;

                    if (requestDto.Location is not null)
                    {
                        location = await _locationService.CreateLocationAsync(requestDto.Location);
                        requestDto.Entrepreneur.LocationId = location?.Id;
                    }
                    else if (requestDto.Entrepreneur.LocationId is not null)
                    {
                        location = await _locationService.GetLocationByIdAsync(requestDto.Entrepreneur.LocationId.Value);
                    }

                    TaxationFormatResponse? taxationFormat = null;

                    if (requestDto.TaxationFormat is not null)
                    {
                        taxationFormat = await _taxationFormatService.CreateTaxationFormatAsync(requestDto.TaxationFormat);
                        requestDto.Entrepreneur.TaxationFormatId = taxationFormat?.Id;
                    }
                    else if (requestDto.Entrepreneur.TaxationFormatId is not null)
                    {
                        taxationFormat = await _taxationFormatService.GetTaxationFormatByIdAsync(requestDto.Entrepreneur.TaxationFormatId.Value);
                    }

                    var createdUser = await CreateUserAsync(requestDto.User, Role.Entrepreneur);

                    requestDto.Entrepreneur.UserId = createdUser.Id;

                    var createdEntrepreneur = await _entrepreneurService.CreateEntrepreneurAsync(requestDto.Entrepreneur);

                    await _transactionManager.CommitAsync();

                    return new RegistrationResponse
                    {
                        User = createdUser,
                        Location = location,
                        TaxationFormat = taxationFormat,
                        Entrepreneur = createdEntrepreneur
                    };
                }
                else if (requestDto.Accountant is not null)
                {
                    SpecializationResponse? specialization = null;

                    if (requestDto.Specialization is not null)
                    {
                        specialization = await _specializationService.CreateSpecializationAsync(requestDto.Specialization);
                        requestDto.Accountant.SpecializationId = specialization?.Id;
                    }
                    else if (requestDto.Accountant.SpecializationId is not null)
                    {
                        specialization = await _specializationService.GetSpecializationByIdAsync(requestDto.Accountant.SpecializationId.Value);
                    }

                    var createdUser = await CreateUserAsync(requestDto.User, Role.Accountant);

                    requestDto.Accountant.UserId = createdUser.Id;

                    var createdAccountant = await _accountantService.CreateAccountantAsync(requestDto.Accountant);

                    await _transactionManager.CommitAsync();

                    return new RegistrationResponse
                    {
                        User = createdUser,
                        Specialization = specialization,
                        Accountant = createdAccountant
                    };
                }
                else
                {
                    throw GlobalExceptionHandler.ThrowInvalidArgument();
                }
            }
            catch
            {
                try
                {
                    await _transactionManager.RollbackAsync();
                }
                catch
                {
                    // a rollback nem irja felül az eredeti exceptiont, így itt nem dobunk újabb hibát
                }

                throw;
            }
        }
    }
}