using Domain.Model;
using Infrastructure.Repository;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class AccountantRepositoryTests : RepositoryTestBase<Accountant>
    {
        public AccountantRepositoryTests() : base((context, dbSet) => context.Accountants = dbSet)
        {
        }

        private static Accountant CreateAccountant(
            int id = 1,
            string companyName = "Test Könyvelő Kft.",
            string registrationNumber = "REG-123456",
            int? specializationId = null)
        {
            return new Accountant
            {
                Id = id,
                UserId = id,
                CompanyName = companyName,
                RegistrationNumber = registrationNumber,
                SpecializationId = specializationId,
                Specialization = null,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };
        }

        private static void AssertResponseMatches(Accountant expected, Accountant? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<Accountant>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.UserId, actual.UserId);
            Assert.Equal(expected.CompanyName, actual.CompanyName);
            Assert.Equal(expected.RegistrationNumber, actual.RegistrationNumber);
            Assert.Equal(expected.SpecializationId, actual.SpecializationId);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfAccountants()
        {
            //  Arrange
            Accountant accountant = CreateAccountant(1, "Test Kft.", "REG-123456");
            Accountant accountant2 = CreateAccountant(2, "Test2 Bt.", "REG-654321", 3);

            var accountants = new List<Accountant> { accountant, accountant2 };

            IAsyncEnumerator<Accountant> rowEnumerator = accountants.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetAllAsync();

            var actualAccountants = result.ToList();

            //  Assert
            Assert.Equal("get_all_accountants()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsAssignableFrom<IEnumerable<Accountant>>(result);

            Assert.Equal(accountants.Count, actualAccountants.Count);

            for (int i = 0; i < accountants.Count; i++)
                AssertResponseMatches(accountants[i], actualAccountants[i]);
        }

        [Fact]
        public async Task GetAllAsync_WhenNoAccountantsExist_ReturnsEmptyList()
        {
            //  Arrange

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetAllAsync();

            var actualAccountants = result.ToList();

            //  Assert
            Assert.Equal("get_all_accountants()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Accountant>>(result);
            Assert.Empty(actualAccountants);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.GetAllAsync());

            //  Assert
            Assert.Equal("get_all_accountants()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsAccountant()
        {
            //  Arrange
            int accountantId = 1;

            Accountant accountant = CreateAccountant(accountantId);

            var rows = new List<Accountant> { accountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetByIdAsync(accountantId);

            //  Assert
            Assert.Equal("get_accountant_by_id()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(accountant, result);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
        {
            //  Arrange
            int accountantId = 99;

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetByIdAsync(accountantId);

            //  Assert
            Assert.Equal("get_accountant_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int accountantId = 1;

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.GetByIdAsync(accountantId));

            //  Assert
            Assert.Equal("get_accountant_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByRegistrationNumberAsync_WithValidRegistrationNumber_ReturnsAccountant()
        {
            //  Arrange
            string registrationNumber = "123456";

            Accountant accountant = CreateAccountant(1, "Test Kft.", registrationNumber);

            var rows = new List<Accountant> { accountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetByRegistrationNumberAsync(registrationNumber);

            //  Assert
            Assert.Equal("get_accountant_by_registration_number()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(accountant, result);

            Assert.False(string.IsNullOrWhiteSpace(result.RegistrationNumber));
            Assert.Equal(registrationNumber, result.RegistrationNumber);
        }

        [Fact]
        public async Task GetByRegistrationNumberAsync_WithNonExistingRegistrationNumber_ReturnsNull()
        {
            //  Arrange

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetByRegistrationNumberAsync("XXX-000000");

            //  Assert
            Assert.Equal("get_accountant_by_registration_number()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByRegistrationNumberAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string registrationNumber = "REG-123456";

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.GetByRegistrationNumberAsync(registrationNumber));

            //  Assert
            Assert.Equal("get_accountant_by_registration_number()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WithExistingCompanyName_ReturnsAccountant()
        {
            //  Arrange
            string companyName = "Test Kft.";

            Accountant accountant = CreateAccountant(1, companyName, "123456");

            var rows = new List<Accountant> { accountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetByCompanyNameAsync(companyName);

            //  Assert
            Assert.Equal("get_accountant_by_company_name()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(accountant, result);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WithNonExistingCompanyName_ReturnsNull()
        {
            //  Arrange

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.GetByCompanyNameAsync("Not Existing Kft.");

            //  Assert
            Assert.Equal("get_accountant_by_company_name()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.GetByCompanyNameAsync("Test Kft."));

            //  Assert
            Assert.Equal("get_accountant_by_company_name()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidAccountant_ReturnsAccountant()
        {
            //  Arrange
            Accountant accountant = new Accountant
            {
                UserId = 1,
                CompanyName = "Test Kft.",
                RegistrationNumber = "123456",
                SpecializationId = 2
            };

            Accountant createdAccountant = new Accountant
            {
                Id = accountant.Id,
                UserId = accountant.UserId,
                CompanyName = accountant.CompanyName,
                RegistrationNumber = accountant.RegistrationNumber,
                SpecializationId = accountant.SpecializationId
            };

            var rows = new List<Accountant> { createdAccountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.AddAsync(accountant);

            //  Assert
            Assert.Equal("add_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsType<Accountant>(result);

            Assert.NotSame(accountant, result);

            Assert.Equal(accountant.UserId, result.UserId);
            Assert.Equal(accountant.CompanyName, result.CompanyName);
            Assert.Equal(accountant.RegistrationNumber, result.RegistrationNumber);
            Assert.Equal(accountant.SpecializationId, result.SpecializationId);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Accountant accountant = new Accountant
            {
                UserId = 1,
                CompanyName = "Test Kft.",
                RegistrationNumber = "123456"
            };

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.AddAsync(accountant));

            //  Assert
            Assert.Equal("add_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidAccountant_ReturnsAccountant()
        {
            //  Arrange
            Accountant existingAccountant = CreateAccountant(1, "Old Kft.", "123456", 1);

            Accountant accountant = CreateAccountant(1, "New Kft.", "654321", 2);

            var rows = new List<Accountant> { existingAccountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.UpdateAsync(accountant);

            //  Assert
            Assert.Equal("update_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(accountant, result);

            AssertResponseMatches(existingAccountant, result);
        }

        [Fact]
        public async Task UpdateAsync_WithCompanyNameFieldUpdate_ReturnsUpdatedAccountant()
        {
            //  Arrange
            Accountant existingAccountant = CreateAccountant(1, "Old Kft.", "123456");

            Accountant accountant = new Accountant
            {
                Id = 1,
                CompanyName = "New Kft."
            };

            var rows = new List<Accountant> { existingAccountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.UpdateAsync(accountant);

            //  Assert
            Assert.Equal("update_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(accountant, result);

            AssertResponseMatches(existingAccountant, result);
        }

        [Fact]
        public async Task UpdateAsync_WithRegistrationNumberFieldUpdate_ReturnsUpdatedAccountant()
        {
            //  Arrange
            Accountant existingAccountant = CreateAccountant(1, "Old Kft.", "123456");

            Accountant accountant = new Accountant
            {
                Id = 1,
                RegistrationNumber = "654321"
            };

            var rows = new List<Accountant> { existingAccountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.UpdateAsync(accountant);

            //  Assert
            Assert.Equal("update_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(accountant, result);

            AssertResponseMatches(existingAccountant, result);
        }

        [Fact]
        public async Task UpdateAsync_WithSpecializationFieldUpdate_ReturnsUpdatedAccountant()
        {
            //  Arrange
            Accountant existingAccountant = CreateAccountant(1, "Old Kft.", "123456", 1);

            Accountant accountant = new Accountant
            {
                Id = 1,
                SpecializationId = 2
            };

            var rows = new List<Accountant> { existingAccountant };
            IAsyncEnumerator<Accountant> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.UpdateAsync(accountant);

            //  Assert
            Assert.Equal("update_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(accountant, result);

            AssertResponseMatches(existingAccountant, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Accountant accountant = CreateAccountant(1, "New Kft.", "REG-123456");

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.UpdateAsync(accountant));

            //  Assert
            Assert.Equal("update_accountant()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int accountantId = 1;

            var rows = new List<bool> { true };
            IAsyncEnumerator<bool> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            boolQueryRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var result = await accountantRepository.SoftDeleteAsync(accountantId);

            //  Assert
            Assert.Equal("soft_delete_accountant()", CalledFunctionName(sqlQueryProvider));

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int accountantId = 1;

            boolQueryRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var accountantRepository = new AccountantRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantRepository.SoftDeleteAsync(accountantId));

            //  Assert
            Assert.Equal("soft_delete_accountant()", CalledFunctionName(sqlQueryProvider));

            Assert.Equal("Database error", exception.Message);
        }
    }
}
