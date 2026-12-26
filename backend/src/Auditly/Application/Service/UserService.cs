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
        private readonly ITransactionManager _transactionManager;
        private readonly ILocationService _locationService;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IEntrepreneurService entrepreneurService,
            ITransactionManager transactionManager,
            ILocationService locationService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _entrepreneurService = entrepreneurService;
            _transactionManager = transactionManager;
            _locationService = locationService;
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
            if (string.IsNullOrWhiteSpace(requestDto.FullName)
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

            if (string.IsNullOrWhiteSpace(requestDto.FullName))
            {
                if (requestDto.FullName is not null)
                {
                    GlobalExceptionHandler.ThrowInvalidArgument();
                }
            }

            if (string.IsNullOrWhiteSpace(requestDto.Email))
            {
                if (requestDto.Email is not null)
                {
                    GlobalExceptionHandler.ThrowInvalidArgument();
                }
            }

            if (requestDto.Phone is not null && string.IsNullOrWhiteSpace(requestDto.Phone))
                GlobalExceptionHandler.ThrowInvalidArgument();

            if (string.IsNullOrWhiteSpace(requestDto.Password))
            {
                if (requestDto.Password is not null)
                {
                    GlobalExceptionHandler.ThrowInvalidArgument();
                }
            }

            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                GlobalExceptionHandler.ThrowNotFound();

            if (requestDto.Email is not null && requestDto.Email != user.Email)
            {
                var existingUser = await _userRepository.GetByEmailAsync(requestDto.Email);
                if (existingUser is not null)
                    GlobalExceptionHandler.ThrowEmailAlreadyExists();
            }

            bool isUpdated = false;

            if (user.FullName != requestDto.FullName && requestDto.FullName is not null)
            {
                user.FullName = requestDto.FullName;
                isUpdated = true;
            }

            if (user.Email != requestDto.Email && requestDto.Email is not null)
            {
                user.Email = requestDto.Email;
                isUpdated = true;
            }

            if (requestDto.Phone is not null && user.Phone != requestDto.Phone)
            {
                user.Phone = requestDto.Phone;
                isUpdated = true;
            }

            if (requestDto.Password is not null)
            {
                var passwordResult = _passwordHasher.Hash(requestDto.Password);
                if (user.PasswordHash != passwordResult.hash)
                {
                    user.PasswordHash = passwordResult.hash;
                    user.PasswordSalt = passwordResult.salt;
                    isUpdated = true;
                }
            }

            await _userRepository.UpdateAsync(user);

            return ToResponse(user);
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
            if(requestDto is null || requestDto.User is null ||
                (requestDto.Entrepreneur is null && requestDto.Accountant is null) ||
                (requestDto.Entrepreneur is not null && requestDto.Accountant is not null))
                throw GlobalExceptionHandler.ThrowInvalidArgument();

            await _transactionManager.BeginAsync();

            try
            {
                LocationResponse? location = null;

                if (requestDto.LocationId is not null)
                    location = await _locationService.GetLocationByIdAsync(requestDto.LocationId.Value);

                if (requestDto.Entrepreneur is not null)
                {
                    var createdUser = await CreateUserAsync(requestDto.User, Role.Entrepreneur);

                    requestDto.Entrepreneur.UserId = createdUser.Id;
                    requestDto.Entrepreneur.LocationId = location?.Id;

                    var createdEntrepreneur = await _entrepreneurService.CreateEntrepreneurAsync(requestDto.Entrepreneur);

                    await _transactionManager.CommitAsync();

                    return new RegistrationResponse
                    {
                        User = createdUser,
                        Location = location,
                        Entrepreneur = createdEntrepreneur
                    };
                }
                else if (requestDto.Accountant is not null)
                {
                    var createdUser = await CreateUserAsync(requestDto.User, Role.Accountant);

                    requestDto.Accountant.UserId = createdUser.Id;

                    //var createdAccountant = await CreateAccountantAsync(requestDto.Accountant);

                    await _transactionManager.CommitAsync();

                    return new RegistrationResponse
                    {
                        User = createdUser,
                        Location = location,
                        //Accountant = createdAccountant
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