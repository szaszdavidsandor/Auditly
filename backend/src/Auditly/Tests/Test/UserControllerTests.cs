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
            await userService.Received(1).GetAllUsersAsync();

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
    }
}
