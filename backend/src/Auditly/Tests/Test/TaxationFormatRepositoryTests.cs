using Domain.Model;
using Infrastructure.Repository;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class TaxationFormatRepositoryTests : RepositoryTestBase<TaxationFormat>
    {
        public TaxationFormatRepositoryTests() : base((context, dbSet) => context.TaxationFormats = dbSet)
        {
        }

        private static TaxationFormat CreateTaxationFormat(
            int id = 1,
            string name = "Flat-rate tax",
            string? description = "Flat-rate taxation")
        {
            return new TaxationFormat
            {
                Id = id,
                Name = name,
                Description = description,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };
        }

        private static void AssertResponseMatches(TaxationFormat expected, TaxationFormat? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<TaxationFormat>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfTaxationFormats()
        {
            //  Arrange
            TaxationFormat taxationFormat = CreateTaxationFormat(1, "Flat-rate tax", "Flat-rate taxation");
            TaxationFormat taxationFormat2 = CreateTaxationFormat(2, "KATA", "Fixed-rate tax for small taxpayers");

            var taxationFormats = new List<TaxationFormat> { taxationFormat, taxationFormat2 };

            IAsyncEnumerator<TaxationFormat> rowEnumerator = taxationFormats.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.GetAllAsync();

            var actualTaxationFormats = result.ToList();

            //  Assert
            Assert.Equal("get_all_taxation_formats()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsAssignableFrom<IEnumerable<TaxationFormat>>(result);

            Assert.Equal(taxationFormats.Count, actualTaxationFormats.Count);

            for (int i = 0; i < taxationFormats.Count; i++)
                AssertResponseMatches(taxationFormats[i], actualTaxationFormats[i]);
        }

        [Fact]
        public async Task GetAllAsync_WhenNoTaxationFormatsExist_ReturnsEmptyList()
        {
            //  Arrange

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.GetAllAsync();

            var actualTaxationFormats = result.ToList();

            //  Assert
            Assert.Equal("get_all_taxation_formats()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<TaxationFormat>>(result);
            Assert.Empty(actualTaxationFormats);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatRepository.GetAllAsync());

            //  Assert
            Assert.Equal("get_all_taxation_formats()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsTaxationFormat()
        {
            //  Arrange
            int taxationFormatId = 1;

            TaxationFormat taxationFormat = CreateTaxationFormat(taxationFormatId);

            var rows = new List<TaxationFormat> { taxationFormat };
            IAsyncEnumerator<TaxationFormat> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.GetByIdAsync(taxationFormatId);

            //  Assert
            Assert.Equal("get_taxation_format_by_id()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(taxationFormat, result);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
        {
            //  Arrange
            int taxationFormatId = 99;

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.GetByIdAsync(taxationFormatId);

            //  Assert
            Assert.Equal("get_taxation_format_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int taxationFormatId = 1;

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatRepository.GetByIdAsync(taxationFormatId));

            //  Assert
            Assert.Equal("get_taxation_format_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByNameAsync_WithExistingName_ReturnsTaxationFormat()
        {
            //  Arrange
            string name = "Flat-rate tax";

            TaxationFormat taxationFormat = CreateTaxationFormat(1, name);

            var rows = new List<TaxationFormat> { taxationFormat };
            IAsyncEnumerator<TaxationFormat> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.GetByNameAsync(name);

            //  Assert
            Assert.Equal("get_taxation_format_by_name()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(taxationFormat, result);
        }

        [Fact]
        public async Task GetByNameAsync_WithNonExistingName_ReturnsNull()
        {
            //  Arrange
            string name = "Not Existing TaxationFormat";

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.GetByNameAsync(name);

            //  Assert
            Assert.Equal("get_taxation_format_by_name()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByNameAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatRepository.GetByNameAsync("Flat-rate tax"));

            //  Assert
            Assert.Equal("get_taxation_format_by_name()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidTaxationFormat_ReturnsTaxationFormat()
        {
            //  Arrange
            TaxationFormat taxationFormat = new TaxationFormat
            {
                Name = "Flat-rate tax",
                Description = "Flat-rate taxation"
            };

            TaxationFormat createdTaxationFormat = new TaxationFormat
            {
                Id = 1,
                Name = taxationFormat.Name,
                Description = taxationFormat.Description
            };

            var rows = new List<TaxationFormat> { createdTaxationFormat };
            IAsyncEnumerator<TaxationFormat> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.AddAsync(taxationFormat);

            //  Assert
            Assert.Equal("add_taxation_format()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsType<TaxationFormat>(result);

            Assert.NotSame(taxationFormat, result);

            Assert.Equal(createdTaxationFormat.Id, result.Id);
            Assert.Equal(taxationFormat.Name, result.Name);
            Assert.Equal(taxationFormat.Description, result.Description);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            TaxationFormat taxationFormat = new TaxationFormat
            {
                Name = "Flat-rate tax",
                Description = "Flat-rate taxation"
            };

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatRepository.AddAsync(taxationFormat));

            //  Assert
            Assert.Equal("add_taxation_format()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidTaxationFormat_ReturnsTaxationFormat()
        {
            //  Arrange
            TaxationFormat existingTaxationFormat = CreateTaxationFormat(1, "Flat-rate tax", "Flat-rate taxation");

            TaxationFormat taxationFormat = CreateTaxationFormat(1, "KATA", "Fixed-rate tax for small taxpayers");

            var rows = new List<TaxationFormat> { existingTaxationFormat };
            IAsyncEnumerator<TaxationFormat> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.UpdateAsync(taxationFormat);

            //  Assert
            Assert.Equal("update_taxation_format()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(taxationFormat, result);

            AssertResponseMatches(existingTaxationFormat, result);
        }

        [Fact]
        public async Task UpdateAsync_WithNameFieldUpdate_ReturnsUpdatedTaxationFormat()
        {
            //  Arrange
            TaxationFormat existingTaxationFormat = CreateTaxationFormat(1, "Flat-rate tax", "Flat-rate taxation");

            TaxationFormat taxationFormat = CreateTaxationFormat(1, "KATA");

            var rows = new List<TaxationFormat> { existingTaxationFormat };
            IAsyncEnumerator<TaxationFormat> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.UpdateAsync(taxationFormat);

            //  Assert
            Assert.Equal("update_taxation_format()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(taxationFormat, result);

            AssertResponseMatches(existingTaxationFormat, result);
        }

        [Fact]
        public async Task UpdateAsync_WithDescriptionFieldUpdate_ReturnsUpdatedTaxationFormat()
        {
            //  Arrange
            TaxationFormat existingTaxationFormat = CreateTaxationFormat(1, "Flat-rate tax", "Flat-rate taxation");

            TaxationFormat taxationFormat = new TaxationFormat
            {
                Id = 1,
                Description = "Fixed-rate tax for small taxpayers"
            };

            var rows = new List<TaxationFormat> { existingTaxationFormat };
            IAsyncEnumerator<TaxationFormat> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.UpdateAsync(taxationFormat);

            //  Assert
            Assert.Equal("update_taxation_format()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(taxationFormat, result);

            AssertResponseMatches(existingTaxationFormat, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            TaxationFormat taxationFormat = CreateTaxationFormat(1, "KATA", "Fixed-rate tax for small taxpayers");

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatRepository.UpdateAsync(taxationFormat));

            //  Assert
            Assert.Equal("update_taxation_format()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int taxationFormatId = 1;

            var rows = new List<bool> { true };
            IAsyncEnumerator<bool> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            boolQueryRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var result = await taxationFormatRepository.SoftDeleteAsync(taxationFormatId);

            //  Assert
            Assert.Equal("soft_delete_taxation_format()", CalledFunctionName(sqlQueryProvider));

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int taxationFormatId = 1;

            boolQueryRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var taxationFormatRepository = new TaxationFormatRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatRepository.SoftDeleteAsync(taxationFormatId));

            //  Assert
            Assert.Equal("soft_delete_taxation_format()", CalledFunctionName(sqlQueryProvider));

            Assert.Equal("Database error", exception.Message);
        }
    }
}
