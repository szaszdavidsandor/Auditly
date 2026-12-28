using Domain.Model;
using Infrastructure.Repository;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class SpecializationRepositoryTests : RepositoryTestBase<Specialization>
    {
        public SpecializationRepositoryTests() : base((context, dbSet) => context.Specializations = dbSet)
        {
        }

        private static Specialization CreateSpecialization(
            int id = 1,
            string name = "Tax Consulting",
            string? description = "Tax related consulting services")
        {
            return new Specialization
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

        private static void AssertResponseMatches(Specialization expected, Specialization? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<Specialization>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfSpecializations()
        {
            //  Arrange
            Specialization specialization = CreateSpecialization(1, "Tax Consulting", "Tax related consulting services");
            Specialization specialization2 = CreateSpecialization(2, "Payroll", "Payroll management");

            var specializations = new List<Specialization> { specialization, specialization2 };

            IAsyncEnumerator<Specialization> rowEnumerator = specializations.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.GetAllAsync();

            var actualSpecializations = result.ToList();

            //  Assert
            Assert.Equal("get_all_specializations()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsAssignableFrom<IEnumerable<Specialization>>(result);

            Assert.Equal(specializations.Count, actualSpecializations.Count);

            for (int i = 0; i < specializations.Count; i++)
                AssertResponseMatches(specializations[i], actualSpecializations[i]);
        }

        [Fact]
        public async Task GetAllAsync_WhenNoSpecializationsExist_ReturnsEmptyList()
        {
            //  Arrange

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.GetAllAsync();

            var actualSpecializations = result.ToList();

            //  Assert
            Assert.Equal("get_all_specializations()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Specialization>>(result);
            Assert.Empty(actualSpecializations);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationRepository.GetAllAsync());

            //  Assert
            Assert.Equal("get_all_specializations()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsSpecialization()
        {
            //  Arrange
            int specializationId = 1;

            Specialization specialization = CreateSpecialization(specializationId);

            var rows = new List<Specialization> { specialization };
            IAsyncEnumerator<Specialization> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.GetByIdAsync(specializationId);

            //  Assert
            Assert.Equal("get_specialization_by_id()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(specialization, result);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
        {
            //  Arrange
            int specializationId = 99;

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.GetByIdAsync(specializationId);

            //  Assert
            Assert.Equal("get_specialization_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int specializationId = 1;

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationRepository.GetByIdAsync(specializationId));

            //  Assert
            Assert.Equal("get_specialization_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByNameAsync_WithExistingName_ReturnsSpecialization()
        {
            //  Arrange
            string name = "Tax Consulting";

            Specialization specialization = CreateSpecialization(1, name);

            var rows = new List<Specialization> { specialization };
            IAsyncEnumerator<Specialization> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.GetByNameAsync(name);

            //  Assert
            Assert.Equal("get_specialization_by_name()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(specialization, result);
        }

        [Fact]
        public async Task GetByNameAsync_WithNonExistingName_ReturnsNull()
        {
            //  Arrange
            string name = "Not Existing Specialization";

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.GetByNameAsync(name);

            //  Assert
            Assert.Equal("get_specialization_by_name()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByNameAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationRepository.GetByNameAsync("Tax Consulting"));

            //  Assert
            Assert.Equal("get_specialization_by_name()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidSpecialization_ReturnsSpecialization()
        {
            //  Arrange
            Specialization specialization = new Specialization
            {
                Name = "Tax Consulting",
                Description = "Tax related consulting services"
            };

            Specialization createdSpecialization = new Specialization
            {
                Id = 1,
                Name = specialization.Name,
                Description = specialization.Description
            };

            var rows = new List<Specialization> { createdSpecialization };
            IAsyncEnumerator<Specialization> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.AddAsync(specialization);

            //  Assert
            Assert.Equal("add_specialization()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsType<Specialization>(result);

            Assert.NotSame(specialization, result);

            Assert.Equal(createdSpecialization.Id, result.Id);
            Assert.Equal(specialization.Name, result.Name);
            Assert.Equal(specialization.Description, result.Description);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Specialization specialization = new Specialization
            {
                Name = "Tax Consulting",
                Description = "Tax related consulting services"
            };

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationRepository.AddAsync(specialization));

            //  Assert
            Assert.Equal("add_specialization()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidSpecialization_ReturnsSpecialization()
        {
            //  Arrange
            Specialization existingSpecialization = CreateSpecialization(1, "Tax Consulting", "Tax related consulting services");

            Specialization specialization = CreateSpecialization(1, "Payroll", "Payroll management");

            var rows = new List<Specialization> { existingSpecialization };
            IAsyncEnumerator<Specialization> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.UpdateAsync(specialization);

            //  Assert
            Assert.Equal("update_specialization()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(specialization, result);

            AssertResponseMatches(existingSpecialization, result);
        }

        [Fact]
        public async Task UpdateAsync_WithNameFieldUpdate_ReturnsUpdatedSpecialization()
        {
            //  Arrange
            Specialization existingSpecialization = CreateSpecialization(1, "Tax Consulting", "Tax related consulting services");

            Specialization specialization = CreateSpecialization(1, "Payroll");

            var rows = new List<Specialization> { existingSpecialization };
            IAsyncEnumerator<Specialization> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.UpdateAsync(specialization);

            //  Assert
            Assert.Equal("update_specialization()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(specialization, result);

            AssertResponseMatches(existingSpecialization, result);
        }

        [Fact]
        public async Task UpdateAsync_WithDescriptionFieldUpdate_ReturnsUpdatedSpecialization()
        {
            //  Arrange
            Specialization existingSpecialization = CreateSpecialization(1, "Tax Consulting", "Tax related consulting services");

            Specialization specialization = new Specialization
            {
                Id = 1,
                Description = "Payroll management"
            };

            var rows = new List<Specialization> { existingSpecialization };
            IAsyncEnumerator<Specialization> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.UpdateAsync(specialization);

            //  Assert
            Assert.Equal("update_specialization()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(specialization, result);

            AssertResponseMatches(existingSpecialization, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Specialization specialization = CreateSpecialization(1, "Payroll", "Payroll management");

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationRepository.UpdateAsync(specialization));

            //  Assert
            Assert.Equal("update_specialization()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int specializationId = 1;

            var rows = new List<bool> { true };
            IAsyncEnumerator<bool> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            boolQueryRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var result = await specializationRepository.SoftDeleteAsync(specializationId);

            //  Assert
            Assert.Equal("soft_delete_specialization()", CalledFunctionName(sqlQueryProvider));

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int specializationId = 1;

            boolQueryRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var specializationRepository = new SpecializationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationRepository.SoftDeleteAsync(specializationId));

            //  Assert
            Assert.Equal("soft_delete_specialization()", CalledFunctionName(sqlQueryProvider));

            Assert.Equal("Database error", exception.Message);
        }
    }
}
