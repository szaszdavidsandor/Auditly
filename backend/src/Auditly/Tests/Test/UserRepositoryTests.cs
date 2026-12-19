using Application.DTO.Response;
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

        private static User CreateUser(
            int id = 0,
            string? fullName = null,
            string? email = null,
            byte[]? passwordHash = null,
            byte[]? passwordSalt = null,
            Role? role = null,
            bool isDeleted = false,
            DateTime? createdAt = null)
        {
            return new User
            {
                Id = id,
                FullName = fullName ?? string.Empty,
                Email = email ?? string.Empty,
                PasswordHash = passwordHash ?? new byte[0],
                PasswordSalt = passwordSalt ?? new byte[0],
                Role = role ?? Role.Entrepreneur,
                LocationId = null,
                Location = null,
                SpecializationId = null,
                IsDeleted = isDeleted,
                CreatedAt = createdAt ?? DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };
        }

        private static void AssertResponseMatches(User expected, User? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<User>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.FullName, actual.FullName);
            Assert.Equal(expected.Email, actual.Email);
            Assert.Equal(expected.PasswordHash, actual.PasswordHash);
            Assert.Equal(expected.PasswordSalt, actual.PasswordSalt);
            Assert.Equal(expected.Role, actual.Role);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfUsers()
        {
            //  Arrange
            User user = CreateUser(id: 1, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, isDeleted: false, createdAt: DateTime.UtcNow);

            User user2 = CreateUser(id: 2, fullName: "testuser2", email: "testuser2@example.com", passwordHash: new byte[] { 0x74 }, passwordSalt: new byte[] { 0xbb }, role: Role.Entrepreneur, isDeleted: false, createdAt: DateTime.UtcNow);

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
                AssertResponseMatches(users[i], actualUsers[i]);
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
            //  Arrange;
            ((IAsyncEnumerable<User>)dbSet).GetAsyncEnumerator().Throws(new Exception("Database error"));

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

            User user = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            dbSet.FindAsync(userId).Returns(user);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.GetByIdAsync(userId);

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            AssertResponseMatches(user, userRepositoryResult);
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

            User user = CreateUser(id: 1, fullName: "testuser", email: email, passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            MockedFirstOrDefaultAsync(user);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.GetByEmailAsync(email);

            //  Assert
            AssertResponseMatches(user, userRepositoryResult);
        }

        [Fact]
        public async Task GetByEmailAsync_WithNonExistingEmail_ReturnsNull()
        {
            //  Arrange
            MockedFirstOrDefaultAsync(null);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.GetByEmailAsync("notexisting@example.com");

            //  Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string email = "testuser@example.com";

            User user = CreateUser(1, "testuser", email, new byte[] { 0x2d }, new byte[] { 0xaa });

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
            User user = CreateUser(fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            User createdUser = CreateUser(id: user.Id, fullName: user.FullName, email: user.Email, passwordHash: user.PasswordHash, passwordSalt: user.PasswordSalt);

            MockedFirstOrDefaultAsync(user);

            dbSet.FindAsync(user.Id).Returns(createdUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.AddAsync(user);

            //  Assert
            await dbSet.Received(1).AddAsync(user);

            await context.Received(1).SaveChangesAsync();

            await dbSet.Received(1).FindAsync(user.Id);

            Assert.NotNull(userRepositoryResult);

            Assert.IsType<User>(userRepositoryResult);

            Assert.NotNull(userRepositoryResult);

            Assert.NotSame(user, userRepositoryResult);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            User user = CreateUser(fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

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
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, fullName: "newname", email: "new@example.com", passwordHash: new byte[] { 0x74 }, passwordSalt: new byte[] { 0xbb });

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(2).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.NotSame(user, userRepositoryResult);

            Assert.Same(existingUser, userRepositoryResult);
        }

        [Fact]
        public async Task UpdateAsync_WithFullNameFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, fullName: "newname");

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(2).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.NotSame(user, userRepositoryResult);

            Assert.Same(existingUser, userRepositoryResult);
        }

        [Fact]
        public async Task UpdateAsync_WithEmailFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, email: "new@example.com");

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(2).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.NotSame(user, userRepositoryResult);

            Assert.Equal(existingUser.FullName, userRepositoryResult.FullName);
            Assert.NotEqual(user.Email, userRepositoryResult.Email);
            Assert.Equal(existingUser.PasswordHash, userRepositoryResult.PasswordHash);
            Assert.Equal(existingUser.PasswordSalt, userRepositoryResult.PasswordSalt);
        }

        [Fact]
        public async Task UpdateAsync_WithPasswordFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, passwordHash: new byte[] { 0x74 }, passwordSalt: new byte[] { 0xbb });

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var userRepositoryResult = await userRepository.UpdateAsync(user);

            //  Assert
            await dbSet.Received(2).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(userRepositoryResult);

            Assert.NotSame(user, userRepositoryResult);

            Assert.Same(existingUser, userRepositoryResult);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, fullName: "newname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            dbSet.FindAsync(user.Id).Returns(existingUser);

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.UpdateAsync(user));

            //  Assert
            await dbSet.Received(1).FindAsync(user.Id);

            dbSet.Received(1).Update(user);

            await context.Received(1).SaveChangesAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int userId = 1;

            User existingUser = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, isDeleted: false, createdAt: DateTime.UtcNow);

            User user = CreateUser(isDeleted: true, createdAt: DateTime.UtcNow);

            dbSet.FindAsync(userId).Returns(existingUser);

            context.SaveChangesAsync().Returns(1);

            context.Set<User>().Returns(dbSet);

            var userRepository = new UserRepository(context);

            DateTime beforeDelete = DateTime.UtcNow;

            //  Act
            var userRepositoryResult = await userRepository.SoftDeleteAsync(userId);

            DateTime afterDelete = DateTime.UtcNow;

            //  Assert
            await dbSet.Received(1).FindAsync(userId);

            dbSet.Received(1).Update(existingUser);

            await context.Received(1).SaveChangesAsync();

            Assert.True(userRepositoryResult);

            dbSet.DidNotReceive().Remove(Arg.Any<User>());

            var userAfterDelete = await dbSet.FindAsync(userId);

            Assert.NotNull(userAfterDelete);

            Assert.True(userAfterDelete.IsDeleted);

            Assert.NotNull(userAfterDelete.DeletedAt);

            Assert.InRange(userAfterDelete.DeletedAt.Value, beforeDelete, afterDelete);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int userId = 1;

            User existingUser = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, isDeleted: false, createdAt: DateTime.UtcNow);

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
