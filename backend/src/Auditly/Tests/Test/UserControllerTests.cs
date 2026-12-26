using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Domain.Enum;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestPlatform.Common;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebApi.Controllers;

namespace Tests.Test
{
    public class UserControllerTests
    {
        private IUserService userService = Substitute.For<IUserService>();

        private int userId = 1;

        private static UserResponse CreateUserResponse(int id = 1, string fullName = "testuser", string email = "testuser@example.com", Role role = Role.Entrepreneur, DateTime? createdAt = null)
        {
            return new UserResponse
            {
                Id = id,
                FullName = fullName,
                Email = email,
                Role = role,
                CreatedAt = createdAt ?? DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(UserResponse expected, UserResponse? actual)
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
        public async Task GetAllUsers_WhenUsersExist_ReturnsOkWithUserResponses()
        {
            // Arrange
            var controller = new UserController(userService);

            var users = new List<UserResponse>
            {
                CreateUserResponse(),
                CreateUserResponse(id: 2, fullName: "testuser2", email: "testuser2@example.com")
            };

            userService.GetAllUsersAsync().Returns(users);

            // Act
            var result = await controller.GetAllUsers();

            // Assert
            await userService.Received(1).GetAllUsersAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUsers = Assert.IsAssignableFrom<IEnumerable<UserResponse>>(okResult.Value).ToList();
            Assert.Equal(users.Count, actualUsers.Count);

            for (int i = 0; i < users.Count; i++)
            {
                AssertResponseMatches(users[i], actualUsers[i]);
            }
        }

        [Fact]
        public async Task GetAllUsers_WhenNoUsersExist_ReturnsOkWithEmptyList()
        {
            // Arrange
            var controller = new UserController(userService);

            userService.GetAllUsersAsync().Returns(new List<UserResponse>());

            // Act
            var result = await controller.GetAllUsers();

            // Assert
            await userService.Received(1).GetAllUsersAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUsers = Assert.IsAssignableFrom<IEnumerable<UserResponse>>(okResult.Value);
            Assert.Empty(actualUsers);
        }

        [Fact]
        public async Task GetAllUsers_WhenUserServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            userService.GetAllUsersAsync().Throws(new Exception("Service error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAllUsers());

            // Assert
            await userService.Received(1).GetAllUsersAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetUserById_WhenUserExists_ReturnsOkWithUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var user = CreateUserResponse();

            userService.GetUserByIdAsync(userId).Returns(user);

            // Act
            var result = await controller.GetUserById(userId);

            // Assert
            await userService.Received(1).GetUserByIdAsync(userId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(okResult.Value);
            AssertResponseMatches(user, actualUser);
        }

        [Fact]
        public async Task GetUserById_WhenUserDoesNotExist_ReturnsNull()
        {
            // Arrange
            var controller = new UserController(userService);

            userService.GetUserByIdAsync(userId).Returns((UserResponse?)null);

            // Act
            var result = await controller.GetUserById(userId);

            // Assert
            await userService.Received(1).GetUserByIdAsync(userId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task GetUserById_WhenUserServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            var expected = new Exception("service failure");
            userService.GetUserByIdAsync(userId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetUserById(userId));

            // Assert
            Assert.Same(expected, exception);
            await userService.Received(1).GetUserByIdAsync(userId);
        }

        [Fact]
        public async Task CreateUser_WithValidRequest_ReturnsCreatedAtActionWithUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Phone = "+36201234567", Password = "Password123!" };

            var createdUser = CreateUserResponse();

            userService.CreateUserAsync(requestDto, Role.Entrepreneur).Returns(createdUser);

            // Act
            var result = await controller.CreateUser(requestDto);

            // Assert
            await userService.Received(1).CreateUserAsync(requestDto, Role.Entrepreneur);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);

            Assert.Equal(201, createdResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(createdResult.Value);
            Assert.Same(createdUser, actualUser);
            AssertResponseMatches(createdUser, actualUser);
        }

        [Fact]
        public async Task CreateUser_WhenUserServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Phone = "+36201234567", Password = "Password123!" };

            var expected = new Exception("service failure");
            userService.CreateUserAsync(requestDto, Role.Entrepreneur).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateUser(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await userService.Received(1).CreateUserAsync(requestDto, Role.Entrepreneur);
        }

        [Fact]
        public async Task Registration_WithValidRequest_ReturnsCreatedWithRegistrationResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new RegistrationRequest
            {
                User = new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Phone = "+36201234567", Password = "Password123!" },
                Entrepreneur = new CreateEntrepreneurRequest { CompanyName = "testcompany", TaxNumber = "12345676-1-42" }
            };

            var registrationResponse = new RegistrationResponse
            {
                User = CreateUserResponse(),
                Entrepreneur = new EntrepreneurResponse { Id = 1, UserId = 1, CompanyName = "testcompany" }
            };

            userService.RegistrationAsync(requestDto).Returns(registrationResponse);

            // Act
            var result = await controller.Registration(requestDto);

            // Assert
            await userService.Received(1).RegistrationAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);

            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<RegistrationResponse>(createdResult.Value);
            Assert.Same(registrationResponse, actual);
        }

        [Fact]
        public async Task Registration_WhenUserServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new RegistrationRequest
            {
                User = new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Phone = "+36201234567", Password = "Password123!" },
                Entrepreneur = new CreateEntrepreneurRequest { CompanyName = "testcompany", TaxNumber = "12345676-1-42" }
            };

            var expected = new Exception("service failure");
            userService.RegistrationAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.Registration(requestDto));

            // Assert
            await userService.Received(1).RegistrationAsync(requestDto);
            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task UpdateUser_WithValidRequest_ReturnsOkWithUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = "newname", Email = "new@example.com", Password = "NewPassword123!" };

            var updatedUser = CreateUserResponse(id: userId, fullName: "newname", email: "new@example.com");

            userService.UpdateUserAsync(userId, requestDto).Returns(updatedUser);

            // Act
            var result = await controller.UpdateUser(userId, requestDto);

            // Assert
            await userService.Received(1).UpdateUserAsync(userId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Same(updatedUser, actualUser);
            Assert.Equal(requestDto.FullName, actualUser.FullName);
            Assert.Equal(requestDto.Email, actualUser.Email);
            AssertResponseMatches(updatedUser, actualUser);
        }

        [Fact]
        public async Task UpdateUser_WithFullNameFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = "newname", Email = null, Password = null };

            var updatedUser = CreateUserResponse(id: userId, fullName: "newname", email: "old@example.com");

            userService.UpdateUserAsync(userId, requestDto).Returns(updatedUser);

            // Act
            var result = await controller.UpdateUser(userId, requestDto);

            // Assert
            await userService.Received(1).UpdateUserAsync(userId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Equal(requestDto.FullName, actualUser.FullName);
            Assert.Equal("old@example.com", actualUser.Email);
            AssertResponseMatches(updatedUser, actualUser);
        }

        [Fact]
        public async Task UpdateUser_WithEmailFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = null, Email = "new@example.com", Password = null };

            var updatedUser = CreateUserResponse(id: userId, fullName: "oldname", email: "new@example.com");

            userService.UpdateUserAsync(userId, requestDto).Returns(updatedUser);

            // Act
            var result = await controller.UpdateUser(userId, requestDto);

            // Assert
            await userService.Received(1).UpdateUserAsync(userId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Equal("oldname", actualUser.FullName);
            Assert.Equal(requestDto.Email, actualUser.Email);
            AssertResponseMatches(updatedUser, actualUser);
        }

        [Fact]
        public async Task UpdateUser_WithPasswordFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = null, Email = null, Password = "NewPassword123!" };

            var updatedUser = CreateUserResponse(id: userId, fullName: "oldname", email: "old@example.com");

            userService.UpdateUserAsync(userId, requestDto).Returns(updatedUser);

            // Act
            var result = await controller.UpdateUser(userId, requestDto);

            // Assert
            await userService.Received(1).UpdateUserAsync(userId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Equal("oldname", actualUser.FullName);
            Assert.Equal("old@example.com", actualUser.Email);
            AssertResponseMatches(updatedUser, actualUser);
        }

        [Fact]
        public async Task UpdateUser_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = "newname", Email = "new@example.com", Password = "NewPassword123!" };

            var expected = new Exception("service failure");
            userService.UpdateUserAsync(userId, requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.UpdateUser(userId, requestDto));

            // Assert
            await userService.Received(1).UpdateUserAsync(userId, requestDto);

            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task SoftDeleteUser_WithValidIdAndExistingUser_ReturnsNoContent()
        {
            // Arrange
            var controller = new UserController(userService);

            userService.SoftDeleteUserAsync(userId).Returns(true);

            // Act
            var result = await controller.SoftDeleteUser(userId);

            // Assert
            await userService.Received(1).SoftDeleteUserAsync(userId);

            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task SoftDeleteUser_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            var expected = new Exception("service failure");
            userService.SoftDeleteUserAsync(userId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.SoftDeleteUser(userId));

            // Assert
            await userService.Received(1).SoftDeleteUserAsync(userId);

            Assert.Same(expected, exception);
        }

    }
}
