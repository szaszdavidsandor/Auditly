using Domain.Enum;
using Domain.Model;
using Infrastructure.Repository;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class UserRepositoryTests : RepositoryTestBase<User>
    {
        public UserRepositoryTests() : base((context, dbSet) => context.Users = dbSet)
        {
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
                Phone = "+36201234567",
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

            IAsyncEnumerator<User> rowEnumerator = users.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.GetAllAsync();

            var actualList = result.ToList();

            //  Assert
            Assert.Equal("get_all_users()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsAssignableFrom<IEnumerable<User>>(result);

            Assert.Equal(users.Count, actualList.Count);

            for (int i = 0; i < users.Count; i++)
                AssertResponseMatches(users[i], actualList[i]);
        }

        [Fact]
        public async Task GetAllAsync_WhenNoUsersExist_ReturnsEmptyList()
        {
            //  Arrange

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.GetAllAsync();

            var actualList = result.ToList();

            //  Assert
            Assert.Equal("get_all_users()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<User>>(result);
            Assert.Empty(actualList);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.GetAllAsync());

            //  Assert
            Assert.Equal("get_all_users()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsUser()
        {
            //  Arrange
            int userId = 1;

            User user = CreateUser(id: userId, fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            var rows = new List<User> { user };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.GetByIdAsync(userId);

            //  Assert
            Assert.Equal("get_user_by_id()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(user, result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int userId = 1;

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.GetByIdAsync(userId));

            //  Assert
            Assert.Equal("get_user_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByEmailAsync_WithValidEmail_ReturnsUser()
        {
            //  Arrange
            string email = "testuser@example.com";

            User user = CreateUser(id: 1, fullName: "testuser", email: email, passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            var rows = new List<User> { user };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.GetByEmailAsync(email);

            //  Assert
            Assert.Equal("get_user_by_email()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(user, result);
        }

        [Fact]
        public async Task GetByEmailAsync_WithNonExistingEmail_ReturnsNull()
        {
            //  Arrange

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.GetByEmailAsync("notexisting@example.com");

            //  Assert
            Assert.Equal("get_user_by_email()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByEmailAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string email = "testuser@example.com";

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.GetByEmailAsync(email));

            //  Assert
            Assert.Equal("get_user_by_email()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidUser_ReturnsUser()
        {
            //  Arrange
            User user = CreateUser(fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            User createdUser = CreateUser(id: user.Id, fullName: user.FullName, email: user.Email, passwordHash: user.PasswordHash, passwordSalt: user.PasswordSalt);

            var rows = new List<User> { createdUser };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.AddAsync(user);

            //  Assert
            Assert.Equal("add_user()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsType<User>(result);

            Assert.NotSame(user, result);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            User user = CreateUser(fullName: "testuser", email: "testuser@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.AddAsync(user));

            //  Assert
            Assert.Equal("add_user()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidIdAndUser_ReturnsUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, fullName: "newname", email: "new@example.com", passwordHash: new byte[] { 0x74 }, passwordSalt: new byte[] { 0xbb });

            var rows = new List<User> { existingUser };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.UpdateAsync(user);

            //  Assert
            Assert.Equal("update_user()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(user, result);

            AssertResponseMatches(existingUser, result);
        }

        [Fact]
        public async Task UpdateAsync_WithFullNameFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, fullName: "newname");

            var rows = new List<User> { existingUser };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.UpdateAsync(user);

            //  Assert
            Assert.Equal("update_user()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(user, result);

            AssertResponseMatches(existingUser, result);
        }

        [Fact]
        public async Task UpdateAsync_WithEmailFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, email: "new@example.com");

            var rows = new List<User> { existingUser };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.UpdateAsync(user);

            //  Assert
            Assert.Equal("update_user()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(user, result);

            Assert.Equal(existingUser.FullName, result.FullName);
            Assert.NotEqual(user.Email, result.Email);
            Assert.Equal(existingUser.PasswordHash, result.PasswordHash);
            Assert.Equal(existingUser.PasswordSalt, result.PasswordSalt);
        }

        [Fact]
        public async Task UpdateAsync_WithPasswordFieldUpdate_ReturnsUpdatedUser()
        {
            //  Arrange
            User existingUser = CreateUser(id: 1, fullName: "oldname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa }, role: Role.Entrepreneur, createdAt: DateTime.UtcNow);

            User user = CreateUser(id: 1, passwordHash: new byte[] { 0x74 }, passwordSalt: new byte[] { 0xbb });

            var rows = new List<User> { existingUser };
            IAsyncEnumerator<User> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.UpdateAsync(user);

            //  Assert
            Assert.Equal("update_user()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(user, result);

            AssertResponseMatches(existingUser, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            User user = CreateUser(id: 1, fullName: "newname", email: "old@example.com", passwordHash: new byte[] { 0x2d }, passwordSalt: new byte[] { 0xaa });

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.UpdateAsync(user));

            //  Assert
            Assert.Equal("update_user()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int userId = 1;

            var rows = new List<bool> { true };
            IAsyncEnumerator<bool> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            boolQueryRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var userRepository = new UserRepository(context);

            //  Act
            var result = await userRepository.SoftDeleteAsync(userId);

            //  Assert
            Assert.Equal("soft_delete_user()", CalledFunctionName(sqlQueryProvider));

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int userId = 1;

            boolQueryRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var userRepository = new UserRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => userRepository.SoftDeleteAsync(userId));

            //  Assert
            Assert.Equal("soft_delete_user()", CalledFunctionName(sqlQueryProvider));

            Assert.Equal("Database error", exception.Message);
        }
    }
}
