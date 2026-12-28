using Domain.Model;
using Infrastructure.Repository;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class EntrepreneurRepositoryTests : RepositoryTestBase<Entrepreneur>
    {
        public EntrepreneurRepositoryTests() : base((context, dbSet) => context.Entrepreneurs = dbSet)
        {
        }

        private static Entrepreneur CreateEntrepreneur(
            int id = 1, 
            string companyName = "Test Kft.", 
            string taxNumber = "12345678-1-42",
            int? locationId = null)
        {
            return new Entrepreneur
            {
                Id = id,
                UserId = id,
                CompanyName = companyName,
                TaxNumber = taxNumber,
                LocationId = locationId,
                Location = null,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };
        }

        private static void AssertResponseMatches(Entrepreneur expected, Entrepreneur? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<Entrepreneur>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.UserId, actual.UserId);
            Assert.Equal(expected.CompanyName, actual.CompanyName);
            Assert.Equal(expected.TaxNumber, actual.TaxNumber);
            Assert.Equal(expected.LocationId, actual.LocationId);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfEntrepreneurs()
        {
            //  Arrange
            Entrepreneur entrepreneur = CreateEntrepreneur(1, "Test Kft.", "12345678-1-42", 1);
            Entrepreneur entrepreneur2 = CreateEntrepreneur(2, "Test2 Bt.", "87654321-2-13", 2);

            var entrepreneurs = new List<Entrepreneur> { entrepreneur, entrepreneur2 };

            IAsyncEnumerator<Entrepreneur> rowEnumerator = entrepreneurs.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetAllAsync();

            var actualEntrepreneurs = result.ToList();

            //  Assert
            Assert.Equal("get_all_entrepreneurs()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsAssignableFrom<IEnumerable<Entrepreneur>>(result);

            Assert.Equal(entrepreneurs.Count, actualEntrepreneurs.Count);

            for (int i = 0; i < entrepreneurs.Count; i++)
                AssertResponseMatches(entrepreneurs[i], actualEntrepreneurs[i]);
        }

        [Fact]
        public async Task GetAllAsync_WhenNoEntrepreneursExist_ReturnsEmptyList()
        {
            //  Arrange

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetAllAsync();

            var actualEntrepreneurs = result.ToList();

            //  Assert
            Assert.Equal("get_all_entrepreneurs()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Entrepreneur>>(result);
            Assert.Empty(actualEntrepreneurs);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetAllAsync());

            //  Assert
            Assert.Equal("get_all_entrepreneurs()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsEntrepreneur()
        {
            //  Arrange
            int entrepreneurId = 1;

            Entrepreneur entrepreneur = CreateEntrepreneur(entrepreneurId);

            var rows = new List<Entrepreneur> { entrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByIdAsync(entrepreneurId);

            //  Assert
            Assert.Equal("get_entrepreneur_by_id()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(entrepreneur, result);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
        {
            //  Arrange
            int entrepreneurId = 99;

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByIdAsync(entrepreneurId);

            //  Assert
            Assert.Equal("get_entrepreneur_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int entrepreneurId = 1;

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetByIdAsync(entrepreneurId));

            //  Assert
            Assert.Equal("get_entrepreneur_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByTaxNumberAsync_WithValidTaxNumber_ReturnsEntrepreneur()
        {
            //  Arrange
            string taxNumber = "12345676-1-42";

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "Test Kft.", taxNumber);

            var rows = new List<Entrepreneur> { entrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByTaxNumberAsync(taxNumber);

            //  Assert
            Assert.Equal("get_entrepreneur_by_tax_number()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(entrepreneur, result);

            Assert.False(string.IsNullOrWhiteSpace(result.TaxNumber));
            Assert.Equal(taxNumber, result.TaxNumber);
        }

        [Fact]
        public async Task GetByTaxNumberAsync_WithNonExistingTaxNumber_ReturnsNull()
        {
            //  Arrange

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByTaxNumberAsync("xxxxxxxx-y-zz");

            //  Assert
            Assert.Equal("get_entrepreneur_by_tax_number()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByTaxNumberAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string taxNumber = "12345678-1-42";

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetByTaxNumberAsync(taxNumber));

            //  Assert
            Assert.Equal("get_entrepreneur_by_tax_number()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WithExistingCompanyName_ReturnsEntrepreneur()
        {
            //  Arrange
            string companyName = "Test Kft.";

            Entrepreneur entrepreneur = CreateEntrepreneur(1, companyName, "12345676-1-42");

            var rows = new List<Entrepreneur> { entrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByCompanyNameAsync(companyName);

            //  Assert
            Assert.Equal("get_entrepreneur_by_company_name()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(entrepreneur, result);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WithNonExistingCompanyName_ReturnsNull()
        {
            //  Arrange

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByCompanyNameAsync("Not Existing Kft.");

            //  Assert
            Assert.Equal("get_entrepreneur_by_company_name()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetByCompanyNameAsync("Test Kft."));

            //  Assert
            Assert.Equal("get_entrepreneur_by_company_name()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidEntrepreneur_ReturnsEntrepreneur()
        {
            //  Arrange
            Entrepreneur entrepreneur = new Entrepreneur
            {
                UserId = 1,
                CompanyName = "Test Kft.",
                TaxNumber = "12345678-1-42",
                LocationId = 1
            };

            Entrepreneur createdEntrepreneur = new Entrepreneur
            {
                Id = entrepreneur.Id,
                UserId = entrepreneur.UserId,
                CompanyName = entrepreneur.CompanyName,
                TaxNumber = entrepreneur.TaxNumber,
                LocationId = entrepreneur.LocationId
            };

            var rows = new List<Entrepreneur> { createdEntrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.AddAsync(entrepreneur);

            //  Assert
            Assert.Equal("add_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsType<Entrepreneur>(result);

            Assert.NotSame(entrepreneur, result);

            Assert.Equal(entrepreneur.UserId, result.UserId);
            Assert.Equal(entrepreneur.CompanyName, result.CompanyName);
            Assert.Equal(entrepreneur.TaxNumber, result.TaxNumber);
            Assert.Equal(entrepreneur.LocationId, result.LocationId);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Entrepreneur entrepreneur = new Entrepreneur
            {
                UserId = 1,
                CompanyName = "Test Kft.",
                TaxNumber = "12345678-1-42"
            };

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.AddAsync(entrepreneur));

            //  Assert
            Assert.Equal("add_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidEntrepreneur_ReturnsEntrepreneur()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42", 1);

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "New Kft.", "87654321-2-13", 2);

            var rows = new List<Entrepreneur> { existingEntrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            Assert.Equal("update_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            AssertResponseMatches(existingEntrepreneur, result);
        }

        [Fact]
        public async Task UpdateAsync_WithCompanyNameFieldUpdate_ReturnsUpdatedEntrepreneur()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42");

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "New Kft.");

            var rows = new List<Entrepreneur> { existingEntrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            Assert.Equal("update_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            AssertResponseMatches(existingEntrepreneur, result);
        }

        [Fact]
        public async Task UpdateAsync_WithTaxNumberFieldUpdate_ReturnsUpdatedEntrepreneur()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42");

            Entrepreneur entrepreneur = new Entrepreneur
            {
                Id = 1,
                TaxNumber = "87654321-2-13"
            };

            var rows = new List<Entrepreneur> { existingEntrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            Assert.Equal("update_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            AssertResponseMatches(existingEntrepreneur, result);
        }

        [Fact]
        public async Task UpdateAsync_WithLocationFieldUpdate_ReturnsUpdatedEntrepreneur()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42", 1);

            Entrepreneur entrepreneur = new Entrepreneur
            {
                Id = 1,
                LocationId = 2
            };

            var rows = new List<Entrepreneur> { existingEntrepreneur };
            IAsyncEnumerator<Entrepreneur> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            Assert.Equal("update_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            AssertResponseMatches(existingEntrepreneur, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Entrepreneur entrepreneur = CreateEntrepreneur(1, "New Kft.", "12345678-1-42");

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.UpdateAsync(entrepreneur));

            //  Assert
            Assert.Equal("update_entrepreneur()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int entrepreneurId = 1;

            var rows = new List<bool> { true };
            IAsyncEnumerator<bool> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            boolQueryRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.SoftDeleteAsync(entrepreneurId);

            //  Assert
            Assert.Equal("soft_delete_entrepreneur()", CalledFunctionName(sqlQueryProvider));

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int entrepreneurId = 1;

            boolQueryRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.SoftDeleteAsync(entrepreneurId));

            //  Assert
            Assert.Equal("soft_delete_entrepreneur()", CalledFunctionName(sqlQueryProvider));

            Assert.Equal("Database error", exception.Message);
        }
    }
}
