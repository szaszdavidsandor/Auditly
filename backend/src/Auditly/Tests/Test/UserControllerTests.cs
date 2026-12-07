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

        [Fact]
        public async Task GetAllUsers_WhenUsersExist_ReturnsOkWithUserResponses()
        {
            // Arrange
            var controller = new UserController(userService);

            var users = new List<UserResponse>
            {
                new UserResponse { Id = 1, FullName = "testuser", Email = "testuser@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow },
                new UserResponse { Id = 2, FullName = "testuser2", Email = "testuser2@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow }
            };

            userService.GetAllUsersAsync().Returns(users);

            // Act
            var result = await controller.GetAllUsers();

            // Assert
            await userService.Received(userId).GetAllUsersAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUsers = Assert.IsAssignableFrom<IEnumerable<UserResponse>>(okResult.Value).ToList();
            Assert.Equal(users.Count, actualUsers.Count);

            for (int i = 0; i < users.Count; i++)
            {
                Assert.Equal(users[i].Id, actualUsers[i].Id);
                Assert.Equal(users[i].FullName, actualUsers[i].FullName);
                Assert.Equal(users[i].Email, actualUsers[i].Email);
                Assert.Equal(users[i].Role, actualUsers[i].Role);
                Assert.Equal(users[i].CreatedAt, actualUsers[i].CreatedAt);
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
            await userService.Received(userId).GetAllUsersAsync();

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
            await userService.Received(userId).GetAllUsersAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetUserById_WhenUserExists_ReturnsOkWithUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var user = new UserResponse { Id = 1, FullName = "testuser", Email = "testuser@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow };

            userService.GetUserByIdAsync(userId).Returns(user);

            // Act
            var result = await controller.GetUserById(userId);

            // Assert
            await userService.Received(userId).GetUserByIdAsync(userId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actualUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Equal(user.Id, actualUser.Id);
            Assert.Equal(user.FullName, actualUser.FullName);
            Assert.Equal(user.Email, actualUser.Email);
            Assert.Equal(user.Role, actualUser.Role);
            Assert.Equal(user.CreatedAt, actualUser.CreatedAt);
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
            await userService.Received(userId).GetUserByIdAsync(userId);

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
            Assert.Equal("service failure", exception.Message);
            await userService.Received(userId).GetUserByIdAsync(userId);
        }

        [Fact]
        public async Task CreateUser_WithValidRequest_ReturnsCreatedAtActionWithUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Password = "Password123!" };

            var createdUser = new UserResponse { Id = 1, FullName = "testuser", Email = "testuser@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow };

            userService.CreateUserAsync(requestDto).Returns(createdUser);

            // Act
            var result = await controller.CreateUser(requestDto);

            // Assert
            await userService.Received(1).CreateUserAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);

            Assert.Equal(201, createdResult.StatusCode);

            Assert.Same(createdUser, createdUser);
            Assert.Equal(createdUser.Id, createdUser.Id);
            Assert.Equal(createdUser.FullName, createdUser.FullName);
            Assert.Equal(createdUser.Email, createdUser.Email);
            Assert.Equal(createdUser.Role, createdUser.Role);
            Assert.Equal(createdUser.CreatedAt, createdUser.CreatedAt);
        }

        [Fact]
        public async Task CreateUser_WhenUserServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new CreateUserRequest { FullName = "testuser", Email = "testuser@example.com", Password = "Password123!" };

            var expected = new Exception("service failure");
            userService.CreateUserAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateUser(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await userService.Received(userId).CreateUserAsync(requestDto);
        }

        [Fact]
        public async Task UpdateUser_WithValidRequest_ReturnsOkWithUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = "newname", Email = "new@example.com", Password = "NewPassword123!" };

            var updatedUser = new UserResponse { Id = userId, FullName = "newname", Email = "new@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow };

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
            Assert.Equal(updatedUser.Id, actualUser.Id);
            Assert.Equal(updatedUser.Role, actualUser.Role);
            Assert.Equal(updatedUser.CreatedAt, actualUser.CreatedAt);
        }

        [Fact]
        public async Task UpdateUser_WithFullNameFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = "newname", Email = null, Password = null };

            var updatedUser = new UserResponse { Id = userId, FullName = "newname", Email = "old@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow };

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
            Assert.Equal(updatedUser.Role, actualUser.Role);
            Assert.Equal(updatedUser.CreatedAt, actualUser.CreatedAt);
        }

        [Fact]
        public async Task UpdateUser_WithEmailFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = null, Email = "new@example.com", Password = null };

            var updatedUser = new UserResponse { Id = userId, FullName = "oldname", Email = "new@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow };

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
            Assert.Equal(updatedUser.Role, actualUser.Role);
            Assert.Equal(updatedUser.CreatedAt, actualUser.CreatedAt);
        }

        [Fact]
        public async Task UpdateUser_WithPasswordFieldUpdate_ReturnsUpdatedUserResponse()
        {
            // Arrange
            var controller = new UserController(userService);

            var requestDto = new UpdateUserRequest { FullName = null, Email = null, Password = "NewPassword123!" };

            var updatedUser = new UserResponse { Id = userId, FullName = "oldname", Email = "old@example.com", Role = Role.Entrepreneur, CreatedAt = DateTime.UtcNow };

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
            Assert.Equal(updatedUser.Role, actualUser.Role);
            Assert.Equal(updatedUser.CreatedAt, actualUser.CreatedAt);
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
