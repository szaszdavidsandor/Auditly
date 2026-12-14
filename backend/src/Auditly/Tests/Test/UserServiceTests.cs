using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Application.Services;
using Domain.Enum;
using Domain.Interface;
using Domain.Model;
using Infrastructure.Repository;
using Infrastructure.Security;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System.Net;

namespace Tests.Test
{
    public class UserServiceTests
    {
            private IUserRepository userRepository = Substitute.For<IUserRepository>();
            private IPasswordHasher passwordHasher = Substitute.For<IPasswordHasher>();

        private static User CreateUser(
            int id = 1,
            string fullName = "testuser",
            string email = "testuser@example.com",
            byte[]? passwordHash = null,
            byte[]? passwordSalt = null,
            Role role = Role.Entrepreneur,
            DateTime? createdAt = null)
        {
            return new User
            {
                Id = id,
                FullName = fullName,
                Email = email,
                PasswordHash = passwordHash ?? new byte[] { 0x01 },
                PasswordSalt = passwordSalt ?? new byte[] { 0x02 },
                Role = role,
                LocationId = null,
                Location = null,
                SpecializationId = null,
                IsDeleted = false,
                CreatedAt = createdAt ?? DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };
        }

        private static void AssertResponseMatches(User expected, UserResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<UserResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.FullName, actual.FullName);
            Assert.Equal(expected.Email, actual.Email);
            Assert.Equal(expected.Role, actual.Role);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllUsersAsync_ReturnsListOfUserResponse()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var Users = new List<User>
            {
                CreateUser(1, "testuser", "testuser@example.com", new byte[] { 0x2d }, new byte[] { 0xaa }),
                CreateUser(2, "testuser2", "testuser2@example.com", new byte[] { 0x74 }, new byte[] { 0xbb })
            };

            userRepository.GetAllAsync().Returns(Users);

            //  Act
            var userServiceResult = await userService.GetAllUsersAsync();

            var actualUsers = userServiceResult.ToList();

            //  Assert
            await userRepository.Received(1).GetAllAsync();

            Assert.IsAssignableFrom<IEnumerable<UserResponse>>(userServiceResult);
            Assert.Equal(Users.Count, actualUsers.Count);

            for (int i = 0; i < Users.Count; i++)
                AssertResponseMatches(Users[i], actualUsers[i]);
        }

        [Fact]
        public async Task GetAllUsersAsync_WhenNoUsersExist_ReturnsEmptyList()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            userRepository.GetAllAsync().Returns(new List<User>());

            // Act
            var userServiceResult = await userService.GetAllUsersAsync();
            var actualUsers = userServiceResult.ToList();

            // Assert
            await userRepository.Received(1).GetAllAsync();
            Assert.NotNull(userServiceResult);
            Assert.IsAssignableFrom<IEnumerable<UserResponse>>(userServiceResult);
            Assert.Empty(actualUsers);
        }

        [Fact]
        public async Task GetAllUsersAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            userRepository.GetAllAsync().Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userService.GetAllUsersAsync());

            // Assert
            await userRepository.Received(1).GetAllAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetUserByIdAsync_WithValidId_ReturnsUserResponse()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            User user = CreateUser();

            int userId = 1;

            //  Act
            userRepository.GetByIdAsync(userId).Returns(user);

            var userServiceResult = await userService.GetUserByIdAsync(userId);

            //  Assert
            await userRepository.Received(1).GetByIdAsync(1);

            AssertResponseMatches(user, userServiceResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetUserByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.GetUserByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetUserByIdAsync_WhenUserNotFound_ThrowNotFound()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 99;

            userRepository.GetByIdAsync(userId).Returns((User?)null);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.GetUserByIdAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            //  Assert
            await userRepository.Received(1).GetByIdAsync(userId);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetUserByIdAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            userRepository.GetByIdAsync(1).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userService.GetUserByIdAsync(1));

            // Assert
            await userRepository.Received(1).GetByIdAsync(1);

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task CreateUserAsync_WithValidCreateUserRequest_ReturnsUserResponse()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var requestDto = new CreateUserRequest
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                Password = "Password123!"
            };

            var expectedHash = new byte[] { 0x2d};
            var expectedSalt = new byte[] { 0xaa};


            var createdUser = CreateUser(id: 1, fullName: requestDto.FullName, email: requestDto.Email, passwordHash: expectedHash, passwordSalt: expectedSalt);

            //  Act
            passwordHasher.Hash(requestDto.Password).Returns((expectedHash, expectedSalt));

            userRepository.AddAsync(Arg.Any<User>()).Returns(createdUser);

            var result = await userService.CreateUserAsync(requestDto);

            //  Assert
            await userRepository.Received(1).GetByEmailAsync(requestDto.Email);

            passwordHasher.Received(1).Hash(requestDto.Password);

            await userRepository.Received(1).AddAsync(Arg.Any<User>());

            AssertResponseMatches(createdUser, result);
        }

        public static TheoryData<CreateUserRequest> InvalidCreateUserRequests = new TheoryData<CreateUserRequest>
        {
            new CreateUserRequest { FullName = null, Email = "testuser@example.com", Password = "Password123!" },
            new CreateUserRequest { FullName = "", Email = "testuser@example.com", Password = "Password123!" },
            new CreateUserRequest { FullName = " ", Email = "testuser@example.com", Password = "Password123!" },
            new CreateUserRequest { FullName = "testuser", Email = null, Password = "Password123!" },
            new CreateUserRequest { FullName = "testuser", Email = "", Password = "Password123!" },
            new CreateUserRequest { FullName = "testuser", Email = "\t", Password = "Password123!" },
            new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Password = null },
            new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Password = "" },
            new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Password = "\n" }
        };

        [Theory]
        [MemberData(nameof(InvalidCreateUserRequests))]
        public async Task CreateUserAsync_WithMissingOrWhitespaceFields_ThrowsBadRequest(CreateUserRequest requestDto)
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.CreateUserAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.DidNotReceive().GetByEmailAsync(Arg.Any<string>());

            await userRepository.DidNotReceive().AddAsync(Arg.Any<User>());
            
            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateUserAsync_WhenEmailAlreadyExists_ThrowsConflict()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var requestDto = new CreateUserRequest
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                Password = "Password123!"
            };

            var existingUser = CreateUser(id: 1, fullName: "otheruser", email: requestDto.Email, passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            userRepository.GetByEmailAsync(requestDto.Email).Returns(existingUser);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.CreateUserAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowEmailAlreadyExists());

            //  Assert
            await userRepository.Received(1).GetByEmailAsync(requestDto.Email);

            passwordHasher.DidNotReceive().Hash(requestDto.Password);

            await userRepository.DidNotReceive().AddAsync(Arg.Any<User>());
            
            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateUserAsync_WhenOnlyFullNameMatchesExistingUser_ReturnsUserResponse()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var requestDto = new CreateUserRequest
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                Password = "Password123!"
            };

            var existingUser = CreateUser(id: 1, fullName: requestDto.FullName, email: "exists@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var createdUser = CreateUser(id: 2, fullName: requestDto.FullName, email: requestDto.Email, passwordHash: new byte[] { 0x03 }, passwordSalt: new byte[] { 0x04 });

            passwordHasher.Hash(requestDto.Password).Returns((createdUser.PasswordHash, createdUser.PasswordSalt));

            userRepository.GetByEmailAsync(requestDto.Email).Returns((User?)null);

            userRepository.AddAsync(Arg.Any<User>()).Returns(createdUser);

            //  Act
            var result = await userService.CreateUserAsync(requestDto);

            //  Assert
            await userRepository.Received(1).GetByEmailAsync(requestDto.Email);

            passwordHasher.Received(1).Hash(requestDto.Password);

            await userRepository.Received(1).AddAsync(Arg.Any<User>());

            AssertResponseMatches(createdUser, result);
        }

        [Fact]
        public async Task CreateUserAsync_WhenPasswordAlreadyExists_ReturnsUserResponse()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var requestDto = new CreateUserRequest
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                Password = "Password123!"
            };

            var existingUser = CreateUser(id: 1, fullName: "otheruser", email: "other@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0xaa });

            var newHash = new byte[] { 0x02 };
            var newSalt = new byte[] { 0xcc };

            passwordHasher.Hash(requestDto.Password).Returns((newHash, newSalt));

            userRepository.GetByEmailAsync(requestDto.Email).Returns((User?)null);

            var createdUser = CreateUser(id: 2, fullName: requestDto.FullName, email: requestDto.Email);

            userRepository.AddAsync(Arg.Any<User>()).Returns(createdUser);

            //  Act
            var result = await userService.CreateUserAsync(requestDto);

            //  Assert
            await userRepository.Received(1).GetByEmailAsync(requestDto.Email);

            passwordHasher.Received(1).Hash(requestDto.Password);

            await userRepository.Received(1).AddAsync(Arg.Is<User>(u =>
                u.PasswordHash == newHash && u.PasswordSalt == newSalt));

            AssertResponseMatches(createdUser, result);
            Assert.NotEqual(existingUser.PasswordHash, newHash);
            Assert.NotEqual(existingUser.PasswordSalt, newSalt);
        }

        [Fact]
        public async Task CreateUserAsync_WhenAddAsyncReturnsNull_ThrowsConflict()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var requestDto = new CreateUserRequest
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                Password = "Password123!"
            };

            passwordHasher.Hash(requestDto.Password).Returns((new byte[] { 0x03 }, new byte[] { 0x04 }));

            userRepository.AddAsync(Arg.Any<User>()).Returns((User?)null);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.CreateUserAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            //  Assert
            await userRepository.Received(1).GetByEmailAsync(requestDto.Email);

            passwordHasher.Received(1).Hash(requestDto.Password);

            await userRepository.Received(1).AddAsync(Arg.Any<User>());
            
            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateUserAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            //  Arrange
            var userService = new UserService(userRepository, passwordHasher);

            var requestDto = new CreateUserRequest
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                Password = "Password123!"
            };

            userRepository.GetByEmailAsync(Arg.Any<string>()).Throws(new Exception("Database error"));

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userService.CreateUserAsync(requestDto));

            //  Assert
            await userRepository.Received(1).GetByEmailAsync(requestDto.Email);

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.DidNotReceive().AddAsync(Arg.Any<User>());

            Assert.Equal("Database error", exception.Message);

        }

        [Fact]
        public async Task UpdateUserAsync_WithValidIdAndRequest_ReturnsUserResponse()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var previousUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var existingUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var requestDto = new UpdateUserRequest
            {
                FullName = "newname",
                Email = "new@example.com",
                Password = "NewPassword123!"
            };

            var expectedUser = CreateUser(id: userId, fullName: requestDto.FullName, email: requestDto.Email, passwordHash: new byte[] { 0x03 }, passwordSalt: new byte[] { 0x04 }, role: existingUser.Role, createdAt: existingUser.CreatedAt);

            // Act
            userRepository.GetByIdAsync(userId).Returns(existingUser);

            passwordHasher.Hash(requestDto.Password).Returns((expectedUser.PasswordHash, expectedUser.PasswordSalt));

            userRepository.UpdateAsync(Arg.Any<User>()).Returns(expectedUser);

            var result = await userService.UpdateUserAsync(userId, requestDto);

            // Assert
            await userRepository.Received(1).GetByIdAsync(Arg.Any<int>());

            passwordHasher.Received(1).Hash(Arg.Any<string>());

            await userRepository.Received(1).UpdateAsync(Arg.Any<User>());

            AssertResponseMatches(expectedUser, result);
            Assert.NotEqual(previousUser.FullName, result.FullName);
            Assert.NotEqual(previousUser.Email, result.Email);
        }

        [Fact]
        public async Task UpdateUserAsync_WhenUserNotFound_ThrowNotFound()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 99;
            var requestDto = new UpdateUserRequest
            {
                FullName = "newname",
                Email = "new@example.com",
                Password = "NewPassword123!"
            };

            userRepository.GetByIdAsync(userId).Returns((User?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.UpdateUserAsync(userId, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await userRepository.Received(1).GetByIdAsync(userId);

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.DidNotReceive().UpdateAsync(Arg.Any<User>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateUserAsync_WhenNoValuesProvided_ReturnsNull()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var previousUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var existingUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var requestDto = new UpdateUserRequest
            {
                FullName = null,
                Email = null,
                Password = null
            };

            // Act
            userRepository.GetByIdAsync(userId).Returns(existingUser);
            userRepository.UpdateAsync(Arg.Any<User>()).Returns(existingUser);

            var result = await userService.UpdateUserAsync(userId, requestDto);

            // Assert
            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.DidNotReceive().UpdateAsync(Arg.Any<User>());

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUserAsync_WithFullNameFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var previousUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var existingUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var requestDto = new UpdateUserRequest
            {
                FullName = "newname",
                Email = null,
                Password = null
            };

            var expectedUser = CreateUser(id: userId, fullName: requestDto.FullName, email: existingUser.Email, passwordHash: existingUser.PasswordHash, passwordSalt: existingUser.PasswordSalt, role: existingUser.Role, createdAt: existingUser.CreatedAt);

            // Act
            userRepository.GetByIdAsync(userId).Returns(existingUser);
            userRepository.UpdateAsync(Arg.Any<User>()).Returns(expectedUser);

            var result = await userService.UpdateUserAsync(userId, requestDto);

            // Assert
            await userRepository.Received(1).GetByIdAsync(Arg.Any<int>());

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.Received(1).UpdateAsync(Arg.Any<User>());

            AssertResponseMatches(expectedUser, result);
            Assert.NotEqual(previousUser.FullName, result.FullName);
        }

        [Fact]
        public async Task UpdateUserAsync_WithEmailFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var previousUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var existingUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var requestDto = new UpdateUserRequest
            {
                FullName = null,
                Email = "newname@example.com",
                Password = null
            };

            var expectedUser = CreateUser(id: userId, fullName: existingUser.FullName, email: requestDto.Email, passwordHash: existingUser.PasswordHash, passwordSalt: existingUser.PasswordSalt, role: existingUser.Role, createdAt: existingUser.CreatedAt);

            // Act
            userRepository.GetByIdAsync(userId).Returns(existingUser);
            userRepository.UpdateAsync(Arg.Any<User>()).Returns(expectedUser);

            var result = await userService.UpdateUserAsync(userId, requestDto);

            // Assert
            await userRepository.Received(1).GetByIdAsync(Arg.Any<int>());

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.Received(1).UpdateAsync(Arg.Any<User>());

            AssertResponseMatches(expectedUser, result);
            Assert.NotEqual(previousUser.Email, result.Email);
        }

        [Fact]
        public async Task UpdateUserAsync_WithPasswordFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var previousUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var existingUser = CreateUser(id: userId, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var requestDto = new UpdateUserRequest
            {
                FullName = null,
                Email = null,
                Password = "newpassword"
            };

            var expectedUser = CreateUser(id: userId, fullName: existingUser.FullName, email: existingUser.Email, passwordHash: new byte[] { 0x03 }, passwordSalt: new byte[] { 0x05 }, role: existingUser.Role, createdAt: existingUser.CreatedAt);

            // Act
            userRepository.GetByIdAsync(userId).Returns(existingUser);

            passwordHasher.Hash(requestDto.Password).Returns((expectedUser.PasswordHash, expectedUser.PasswordSalt));

            userRepository.UpdateAsync(Arg.Any<User>()).Returns(expectedUser);

            var result = await userService.UpdateUserAsync(userId, requestDto);

            // Assert
            await userRepository.Received(1).GetByIdAsync(Arg.Any<int>());

            passwordHasher.Received(1).Hash(Arg.Any<string>());

            await userRepository.Received(1).UpdateAsync(Arg.Any<User>());

            AssertResponseMatches(expectedUser, result);
        }

        [Fact]
        public async Task UpdateUserAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var requestDto = new UpdateUserRequest
            {
                FullName = "newname",
                Email = "new@example.com",
                Password = "NewPassword123!"
            };

            // Act
            userRepository.GetByIdAsync(userId).Throws(new Exception("Database error"));

            var userServiceException = await Assert.ThrowsAsync<Exception>(() => userService.UpdateUserAsync(userId, requestDto));

            // Assert
            await userRepository.Received(1).GetByIdAsync(Arg.Any<int>());

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.DidNotReceive().UpdateAsync(Arg.Any<User>());

            Assert.Equal("Database error", userServiceException.Message);
        }

        [Fact]
        public async Task UpdateUserAsync_WithWhitespaceFields_ThrowsArgumentException()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            var requestDto = new UpdateUserRequest
            {
                FullName = " ",
                Email = "",
                Password = "\n"
            };

            // Act
            userRepository.GetByIdAsync(userId).Returns(existingUser);
            userRepository.UpdateAsync(Arg.Any<User>()).Returns(existingUser);

            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.UpdateUserAsync(userId, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            passwordHasher.DidNotReceive().Hash(Arg.Any<string>());

            await userRepository.DidNotReceive().UpdateAsync(Arg.Any<User>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteUserAsync_WithValidIdAndExistingUser_ReturnsTrue()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var existingUser = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            userRepository.GetByIdAsync(userId).Returns(existingUser);
            userRepository.SoftDeleteAsync(userId).Returns(true);

            // Act
            var result = await userService.SoftDeleteUserAsync(userId);

            // Assert
            await userRepository.Received(1).GetByIdAsync(userId);

            await userRepository.Received(1).SoftDeleteAsync(userId);

            Assert.True(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteUserAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int userId)
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.SoftDeleteUserAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await userRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteUserAsync_WhenUserNotFound_ThrowsNotFound()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 99;

            userRepository.GetByIdAsync(userId).Returns((User?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.SoftDeleteUserAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await userRepository.Received(1).GetByIdAsync(userId);

            await userRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteUserAsync_WhenUserIsAlreadyDeleted_ThrowsRecordAlreadyDeleted()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var existingUser = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });
            existingUser.IsDeleted = true;

            userRepository.GetByIdAsync(userId).Returns(existingUser);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userService.SoftDeleteUserAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            await userRepository.Received(1).GetByIdAsync(userId);

            await userRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteUserAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var userService = new UserService(userRepository, passwordHasher);

            int userId = 1;
            var existingUser = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x01 }, passwordSalt: new byte[] { 0x02 });

            userRepository.GetByIdAsync(userId).Returns(existingUser);
            userRepository.SoftDeleteAsync(userId).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userService.SoftDeleteUserAsync(userId));

            // Assert
            await userRepository.Received(1).GetByIdAsync(userId);

            await userRepository.Received(1).SoftDeleteAsync(userId);

            Assert.Equal("Database error", exception.Message);
        }
    }
}
