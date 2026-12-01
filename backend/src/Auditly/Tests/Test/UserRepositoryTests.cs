using Application.DTO.Response;
using Application.Exceptions;
using Domain.Enum;
using Domain.Model;
using Infrastructure.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReceivedExtensions;
using OpenTelemetry.Trace;
using Superpower.Model;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.InteropServices;
using static System.Net.WebRequestMethods;

namespace Tests.Test
{
    public class UserRepositoryTests
    {
        private ConnectionDbContext context = Substitute.For<ConnectionDbContext>(new DbContextOptions<ConnectionDbContext>());

        private DbSet<User> dbSet = Substitute.For<DbSet<User>, IAsyncEnumerable<User>, IQueryable>();

        private IAsyncQueryProvider MockedFirstOrDefaultAsync(User? result)
        {
            var queryProvider = Substitute.For<IAsyncQueryProvider>();

            queryProvider.ExecuteAsync<Task<User?>>(Arg.Any<Expression>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(result));

            ((IQueryable)dbSet).Provider.Returns(queryProvider);
            ((IQueryable)dbSet).Expression.Returns(Expression.Constant(dbSet));

            return queryProvider;
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfUsers()
        {
            //  Arrange
            User user = new User
            {
                Id = 1,
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                LocationId = null,
                Location = null,
                SpecializationId = null,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };

            User user2 = new User
            {
                Id = 2,
                FullName = "testuser2",
                Email = "testuser2@example.com",
                PasswordHash = new byte[] { 0x74 },
                PasswordSalt = new byte[] { 0xbb },
                Role = Role.Entrepreneur,
                LocationId = null,
                Location = null,
                SpecializationId = null,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };

            var users = new List<User> { user, user2 };

            IAsyncEnumerable<User> asyncUsers = users.ToAsyncEnumerable();

            IAsyncEnumerator<User> userEnumerator = asyncUsers.GetAsyncEnumerator();

            ((IAsyncEnumerable<User>)dbSet).GetAsyncEnumerator().Returns(userEnumerator);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.GetAllAsync();

            var actualUsers = userRepositoryResult.ToList();

            //  Assert
            Assert.NotNull(userRepositoryResult);

            Assert.IsAssignableFrom<IEnumerable<User>>(userRepositoryResult);

            Assert.Equal(users.Count, actualUsers.Count);

            for (int i = 0; i < users.Count; i++)
            {
                Assert.Equal(users[i].Id, actualUsers[i].Id);
                Assert.Equal(users[i].FullName, actualUsers[i].FullName);
                Assert.Equal(users[i].Email, actualUsers[i].Email);
                Assert.Equal(users[i].PasswordHash, actualUsers[i].PasswordHash);
                Assert.Equal(users[i].PasswordSalt, actualUsers[i].PasswordSalt);
                Assert.Equal(users[i].Role, actualUsers[i].Role);
                Assert.Equal(users[i].CreatedAt, actualUsers[i].CreatedAt);
            }
        }

        [Fact]
        public async Task GetAllAsync_WhenNoUsersExist_ReturnsEmptyList()
        {
            //  Arrange
            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.GetAllAsync();

            var actualUsers = userRepositoryResult.ToList();

            //  Assert

            Assert.NotNull(userRepositoryResult);
            Assert.IsAssignableFrom<IEnumerable<User>>(userRepositoryResult);
            Assert.Empty(actualUsers);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            ((IAsyncEnumerable<User>)dbSet).Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.GetAllAsync());

            //  Assert
            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsUser()
        {
            //  Arrange
            int userId = 1;

            User user = new User
            {
                Id = userId,
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            dbSet.FindAsync(userId).Returns(user);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.GetByIdAsync(userId);

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            Assert.NotNull(userRepositoryResult);

            Assert.IsType<User>(userRepositoryResult);

            Assert.Equal(user.Id, userRepositoryResult.Id);
            Assert.Equal(user.FullName, userRepositoryResult.FullName);
            Assert.Equal(user.Email, userRepositoryResult.Email);
            Assert.Equal(user.PasswordHash, userRepositoryResult.PasswordHash);
            Assert.Equal(user.PasswordSalt, userRepositoryResult.PasswordSalt);
            Assert.Equal(user.Role, userRepositoryResult.Role);
            Assert.Equal(user.CreatedAt, userRepositoryResult.CreatedAt);
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserNotFound_ThrowsNotFound()
        {
            //  Arrange
            int userId = 99;

            dbSet.FindAsync(userId).Returns((User?)null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.GetByIdAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int userId)
        {
            //  Arrange
            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.GetByIdAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            await dbSet.DidNotReceive().FindAsync(Arg.Any<object[]>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int userId = 1;

            dbSet.FindAsync(userId).Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.GetByIdAsync(userId));

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            Assert.Equal("Database error", exception.Message);
        }


        [Fact]
        public async Task GetByEmailAsync_WithValidEmail_ReturnsUser()
        {
            //  Arrange
            string email = "testuser@example.com";

            User user = new User
            {
                Id = 1,
                FullName = "testuser",
                Email = email,
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            MockedFirstOrDefaultAsync(user);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.GetByEmailAsync(email);

            //  Assert
            Assert.NotNull(userRepositoryResult);

            Assert.IsType<User>(userRepositoryResult);

            Assert.IsType<string>(userRepositoryResult.Email);
            Assert.False(string.IsNullOrWhiteSpace(userRepositoryResult.Email));

            Assert.Equal(user.Id, userRepositoryResult.Id);
            Assert.Equal(user.FullName, userRepositoryResult.FullName);
            Assert.Equal(user.Email, userRepositoryResult.Email);
            Assert.Equal(user.PasswordHash, userRepositoryResult.PasswordHash);
            Assert.Equal(user.PasswordSalt, userRepositoryResult.PasswordSalt);
            Assert.Equal(user.Role, userRepositoryResult.Role);
            Assert.Equal(user.CreatedAt, userRepositoryResult.CreatedAt);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenUserNotFound_ThrowsNotFound()
        {
            //  Arrange
            string email = "notfound@example.com";

            MockedFirstOrDefaultAsync(null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.GetByEmailAsync(email));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            //  Assert
            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData("testuser.example.com")]
        public async Task GetByEmailAsync_WithInvalidEmail_ThrowsInvalidArgument(string? email)
        {
            //  Arrange
            MockedFirstOrDefaultAsync(null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.GetByEmailAsync(email!));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string email = "testuser@example.com";

            User user = new User
            {
                Id = 1,
                FullName = "testuser",
                Email = email,
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            var queryProvider = MockedFirstOrDefaultAsync(user);

            queryProvider.ExecuteAsync<Task<User?>>(Arg.Any<Expression>(), Arg.Any<CancellationToken>())
                .Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.GetByEmailAsync(email));

            //  Assert
            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidUser_ReturnsUser()
        {
            //  Arrange
            User user = new User
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
            };

            MockedFirstOrDefaultAsync(user);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.AddAsync(user);

            //  Assert
            await dbSet.Received(1).AddAsync(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.IsType<User>(userRepositoryResult);

            Assert.Same(user, userRepositoryResult);
        }

        public static TheoryData<User> InvalidUsers = new TheoryData<User>
        {
            new User { FullName = null!, Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = null!, PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = "testuser@example.com", PasswordHash = null!, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = null! },
            new User { FullName = "", Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = " ", Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = "", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = "testuser.example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = "testuser@example.com", PasswordHash = new byte[0], PasswordSalt = new byte[] { 0xaa } },
            new User { FullName = "testuser", Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[0] }
        };

        [Theory]
        [MemberData(nameof(InvalidUsers))]
        public async Task AddAsync_WithInvalidUser_ThrowsInvalidArgument(User? user)
        {
            //  Arrange
            MockedFirstOrDefaultAsync(null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.AddAsync(user!));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            await dbSet.DidNotReceive().AddAsync(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task AddAsync_WhenEmailAlreadyExists_ThrowsEmailAlreadyExists()
        {
            //  Arrange

            User existingUser = new User
            {
                Id = 1,
                FullName = "otheruser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x74 },
                PasswordSalt = new byte[] { 0xbb },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                FullName = "testuser",
                Email = existingUser.Email,
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
            };

            MockedFirstOrDefaultAsync(existingUser);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.AddAsync(user));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowEmailAlreadyExists());

            //  Assert
            await dbSet.DidNotReceive().AddAsync(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            User user = new User
            {
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
            };

            MockedFirstOrDefaultAsync(null);

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.AddAsync(user));

            //  Assert
            await dbSet.Received(1).AddAsync(user);

            await context.Received(1).SaveChangesAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidIdAndUser_ReturnsUser()
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                Id = 1,
                FullName = "newname",
                Email = "new@example.com",
                PasswordHash = new byte[] { 0x74 },
                PasswordSalt = new byte[] { 0xbb }
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(1).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.Same(user, userRepositoryResult);
        }

        [Fact]
        public async Task UpdateAsync_WhenUserNotFound_ThrowNotFound()
        {
            //  Arrange
            User user = new User
            {
                Id = 99,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            context.SaveChangesAsync().Returns(0);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.UpdateAsync(user));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            //  Assert
            await dbSet.Received(1).FirstAsync();

            dbSet.Received(1).Update(user);

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithFullNameFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                Id = 1,
                FullName = "newname"
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(1).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.Equal(user.FullName, userRepositoryResult.FullName);
            Assert.Equal(existingUser.Email, userRepositoryResult.Email);
            Assert.Equal(existingUser.PasswordHash, userRepositoryResult.PasswordHash);
            Assert.Equal(existingUser.PasswordSalt, userRepositoryResult.PasswordSalt);
        }

        [Fact]
        public async Task UpdateAsync_WithEmailFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                Id = 1,
                Email = "new@example.com"
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(1).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.Equal(existingUser.FullName, userRepositoryResult.FullName);
            Assert.Equal(user.FullName, userRepositoryResult.Email);
            Assert.Equal(existingUser.PasswordHash, userRepositoryResult.PasswordHash);
            Assert.Equal(existingUser.PasswordSalt, userRepositoryResult.PasswordSalt);
        }

        [Fact]
        public async Task UpdateAsync_WithPasswordFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                Id = 1,
                PasswordHash = new byte[] { 0x74 },
                PasswordSalt = new byte[] { 0xbb }
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(1).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.Equal(existingUser.FullName, userRepositoryResult.FullName);
            Assert.Equal(existingUser.Email, userRepositoryResult.Email);
            Assert.Equal(user.PasswordHash, userRepositoryResult.PasswordHash);
            Assert.Equal(user.PasswordSalt, userRepositoryResult.PasswordSalt);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task UpdateAsync_WithInvalidIdAndValidUser_ThrowsInvalidArgument(int userId)
        {
            //  Arrange
            User user = new User
            {
                Id = userId,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.UpdateAsync(user));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            await dbSet.Received(1).FindAsync(user.Id);

            dbSet.DidNotReceive().Update(user);

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        public static TheoryData<User> InvalidUpdateUsers = new TheoryData<User>
        {
            new User { Id = 1, FullName = null!, Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { Id = 1, FullName = " ", Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { Id = 1, FullName = "testuser", Email = null!, PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { Id = 1, FullName = "testuser", Email = "\n", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { Id = 1, FullName = "testuser", Email = "testuser.example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = new byte[] { 0xaa } },
            new User { Id = 1, FullName = "testuser", Email = "testuser@example.com", PasswordHash = null!, PasswordSalt = new byte[] { 0xaa } },
            new User { Id = 1, FullName = "testuser", Email = "testuser@example.com", PasswordHash = new byte[] { 0x2d }, PasswordSalt = null! }
        };

        [Theory]
        [MemberData(nameof(InvalidUpdateUsers))]
        public async Task UpdateAsync_WithValidIdAndInvalidUser_ThrowsInvalidArgument(User user)
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            MockedFirstOrDefaultAsync(null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.UpdateAsync(user));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            dbSet.DidNotReceive().Update(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithNullUser_ThrowsInvalidArgument()
        {
            //  Arrange
            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.UpdateAsync(null!));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            await dbSet.DidNotReceive().FindAsync();

            dbSet.DidNotReceive().Update(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WhenEmailAlreadyExists_ThrowEmailAlreadyExists()
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.UpdateAsync(user));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowEmailAlreadyExists());

            //  Assert
            await dbSet.Received(1).FindAsync();

            dbSet.DidNotReceive().Update(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            User existingUser = new User
            {
                Id = 1,
                FullName = "oldname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                Id = 1,
                FullName = "newname",
                Email = "old@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa }
            };

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.UpdateAsync(user));

            //  Assert
            await dbSet.Received(1).FindAsync();

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int userId = 1;

            User existingUser = new User
            {
                Id = userId,
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            User user = new User
            {
                IsDeleted = true,
                CreatedAt = DateTime.UtcNow
            };

            dbSet.FindAsync(userId).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.SoftDeleteAsync(userId);

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            dbSet.Received(1).Update(existingUser);

            await context.Received(1).SaveChangesAsync();

            Assert.False(existingUser.IsDeleted);

            Assert.True(userRepositoryResult);

            dbSet.DidNotReceive().Remove(Arg.Any<User>());

            var userAfterDelete = await dbSet.FindAsync(userId);

            Assert.NotNull(userAfterDelete);

            Assert.True(userAfterDelete.IsDeleted);

            Assert.NotNull(userAfterDelete.DeletedAt);

            Assert.InRange(userAfterDelete.DeletedAt.Value, existingUser.DeletedAt.Value, userAfterDelete.DeletedAt.Value);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenUserNotFound_ThrowNotFound()
        {
            //  Arrange
            int userId = 99;

            dbSet.FindAsync(userId).Returns((User?)null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.SoftDeleteAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            dbSet.DidNotReceive().Update(Arg.Any<User>());

            dbSet.DidNotReceive().Remove(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenUserAlreadyDeleted_ThrowsInvalidOperation()
        {
            //  Arrange
            int userId = 1;

            User existingUser = new User
            {
                Id = userId,
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                IsDeleted = true,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                DeletedAt = DateTime.UtcNow.AddDays(-1)
            };

            dbSet.FindAsync(userId).Returns(existingUser);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.SoftDeleteAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            dbSet.DidNotReceive().Update(Arg.Any<User>());

            dbSet.DidNotReceive().Remove(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.True(existingUser.IsDeleted);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int userId)
        {
            //  Arrange
            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => userRepository.SoftDeleteAsync(userId));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            //  Assert
            await dbSet.DidNotReceive().FindAsync(Arg.Any<object[]>());

            dbSet.DidNotReceive().Update(Arg.Any<User>());

            dbSet.DidNotReceive().Remove(Arg.Any<User>());

            await context.DidNotReceive().SaveChangesAsync();

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int userId = 1;

            User existingUser = new User
            {
                Id = userId,
                FullName = "testuser",
                Email = "testuser@example.com",
                PasswordHash = new byte[] { 0x2d },
                PasswordSalt = new byte[] { 0xaa },
                Role = Role.Entrepreneur,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            dbSet.FindAsync(userId).Returns(existingUser);

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.SoftDeleteAsync(userId));

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            dbSet.Received(1).Update(existingUser);

            dbSet.DidNotReceive().Remove(Arg.Any<User>());

            await context.Received(1).SaveChangesAsync();

            Assert.Equal("Database error", exception.Message);
        }
    }
}
