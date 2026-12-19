using Domain.Model;
using Infrastructure.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System.Linq.Expressions;

namespace Tests.Test
{
    public class EntrepreneurRepositoryTests
    {
        private ConnectionDbContext context = Substitute.For<ConnectionDbContext>(new DbContextOptions<ConnectionDbContext>());

        private DbSet<Entrepreneur> dbSet = Substitute.For<DbSet<Entrepreneur>, IAsyncEnumerable<Entrepreneur>, IQueryable>();

        private IAsyncQueryProvider MockedFirstOrDefaultAsync(Entrepreneur? result)
        {
            var queryProvider = Substitute.For<IAsyncQueryProvider>();

            queryProvider.ExecuteAsync<Task<Entrepreneur?>>(Arg.Any<Expression>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(result));

            ((IQueryable)dbSet).Provider.Returns(queryProvider);
            ((IQueryable)dbSet).Expression.Returns(Expression.Constant(dbSet));

            return queryProvider;
        }

        private static Entrepreneur CreateEntrepreneur(
            int id = 1, 
            string companyName = "Test Kft.", 
            string taxNumber = "12345678-1-42")
        {
            return new Entrepreneur
            {
                Id = id,
                UserId = id,
                CompanyName = companyName,
                TaxNumber = taxNumber,
                LocationId = null,
                Location = null,
                SpecializationId = null,
                Specialization = null,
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
            Assert.Equal(expected.SpecializationId, actual.SpecializationId);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfEntrepreneurs()
        {
            //  Arrange
            Entrepreneur entrepreneur = CreateEntrepreneur(1, "Test Kft.", "12345678-1-42");
            Entrepreneur entrepreneur2 = CreateEntrepreneur(2, "Test2 Bt.", "87654321-2-13");

            var entrepreneurs = new List<Entrepreneur> { entrepreneur, entrepreneur2 };

            IAsyncEnumerable<Entrepreneur> asyncEntrepreneurs = entrepreneurs.ToAsyncEnumerable();

            IAsyncEnumerator<Entrepreneur> entrepreneurEnumerator = asyncEntrepreneurs.GetAsyncEnumerator();

            ((IAsyncEnumerable<Entrepreneur>)dbSet).GetAsyncEnumerator().Returns(entrepreneurEnumerator);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetAllAsync();

            var actualEntrepreneurs = result.ToList();

            //  Assert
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
            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetAllAsync();

            var actualEntrepreneurs = result.ToList();

            //  Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Entrepreneur>>(result);
            Assert.Empty(actualEntrepreneurs);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            ((IAsyncEnumerable<Entrepreneur>)dbSet).GetAsyncEnumerator().Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetAllAsync());

            //  Assert
            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsEntrepreneur()
        {
            //  Arrange
            int entrepreneurId = 1;

            Entrepreneur entrepreneur = CreateEntrepreneur(entrepreneurId);

            dbSet.FindAsync(entrepreneurId).Returns(entrepreneur);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByIdAsync(entrepreneurId);

            //  Assert
            await dbSet.Received(1).FindAsync(entrepreneurId);

            AssertResponseMatches(entrepreneur, result);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
        {
            //  Arrange
            int entrepreneurId = 99;

            dbSet.FindAsync(entrepreneurId).Returns((Entrepreneur?)null);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByIdAsync(entrepreneurId);

            //  Assert
            await dbSet.Received(1).FindAsync(entrepreneurId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int entrepreneurId = 1;

            dbSet.FindAsync(entrepreneurId).Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetByIdAsync(entrepreneurId));

            //  Assert
            await dbSet.Received(1).FindAsync(entrepreneurId);

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByTaxNumberAsync_WithValidTaxNumber_ReturnsEntrepreneur()
        {
            //  Arrange
            string taxNumber = "12345676-1-42";

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "Test Kft.", taxNumber);

            MockedFirstOrDefaultAsync(entrepreneur);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByTaxNumberAsync(taxNumber);

            //  Assert
            AssertResponseMatches(entrepreneur, result);

            Assert.False(string.IsNullOrWhiteSpace(result.TaxNumber));
            Assert.Equal(taxNumber, result.TaxNumber);
        }

        [Fact]
        public async Task GetByTaxNumberAsync_WithNonExistingTaxNumber_ReturnsNull()
        {
            //  Arrange
            MockedFirstOrDefaultAsync(null);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByTaxNumberAsync("xxxxxxxx-y-zz");

            //  Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByTaxNumberAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string taxNumber = "12345678-1-42";

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "Test Kft.", taxNumber);

            var queryProvider = MockedFirstOrDefaultAsync(entrepreneur);

            queryProvider.ExecuteAsync<Task<Entrepreneur?>>(Arg.Any<Expression>(), Arg.Any<CancellationToken>())
                .Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetByTaxNumberAsync(taxNumber));

            //  Assert
            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WithExistingCompanyName_ReturnsEntrepreneur()
        {
            //  Arrange
            string companyName = "Test Kft.";

            Entrepreneur entrepreneur = CreateEntrepreneur(1, companyName, "12345676-1-42");

            MockedFirstOrDefaultAsync(entrepreneur);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByCompanyNameAsync(companyName);

            //  Assert
            AssertResponseMatches(entrepreneur, result);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WithNonExistingCompanyName_ReturnsNull()
        {
            //  Arrange
            MockedFirstOrDefaultAsync(null);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.GetByCompanyNameAsync("Not Existing Kft.");

            //  Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByCompanyNameAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            string companyName = "Test Kft.";

            Entrepreneur entrepreneur = CreateEntrepreneur(1, companyName, "12345676-1-42");

            var queryProvider = MockedFirstOrDefaultAsync(entrepreneur);

            queryProvider.ExecuteAsync<Task<Entrepreneur?>>(Arg.Any<Expression>(), Arg.Any<CancellationToken>())
                .Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.GetByCompanyNameAsync("Test Kft."));

            //  Assert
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
                TaxNumber = "12345678-1-42"
            };

            Entrepreneur createdEntrepreneur = new Entrepreneur
            {
                Id = entrepreneur.Id,
                UserId = entrepreneur.UserId,
                CompanyName = entrepreneur.CompanyName,
                TaxNumber = entrepreneur.TaxNumber
            };

            dbSet.FindAsync(entrepreneur.Id).Returns(createdEntrepreneur);

            context.SaveChangesAsync().Returns(1);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.AddAsync(entrepreneur);

            //  Assert
            await dbSet.Received(1).AddAsync(entrepreneur);

            await context.Received(1).SaveChangesAsync();

            await dbSet.Received(1).FindAsync(entrepreneur.Id);

            Assert.NotNull(result);

            Assert.IsType<Entrepreneur>(result);

            Assert.NotSame(entrepreneur, result);

            Assert.Equal(entrepreneur.UserId, result.UserId);
            Assert.Equal(entrepreneur.CompanyName, result.CompanyName);
            Assert.Equal(entrepreneur.TaxNumber, result.TaxNumber);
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

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.AddAsync(entrepreneur));

            //  Assert
            await dbSet.Received(1).AddAsync(entrepreneur);

            await context.Received(1).SaveChangesAsync();

            await dbSet.DidNotReceive().FindAsync(Arg.Any<object[]>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidEntrepreneur_ReturnsEntrepreneur()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42");

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "New Kft.", "87654321-2-13");


            dbSet.FindAsync(entrepreneur.Id).Returns(existingEntrepreneur);

            context.SaveChangesAsync().Returns(1);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            await dbSet.Received(2).FindAsync(entrepreneur.Id);

            dbSet.Received(1).Update(entrepreneur);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            Assert.Same(existingEntrepreneur, result);
        }

        [Fact]
        public async Task UpdateAsync_WithCompanyNameFieldUpdate_ReturnsUpdatedEntrepreneur()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42");

            Entrepreneur entrepreneur = CreateEntrepreneur
            (1, "New Kft.");

            dbSet.FindAsync(entrepreneur.Id).Returns(existingEntrepreneur);

            context.SaveChangesAsync().Returns(1);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            await dbSet.Received(2).FindAsync(entrepreneur.Id);

            dbSet.Received(1).Update(entrepreneur);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            Assert.Same(existingEntrepreneur, result);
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

            dbSet.FindAsync(entrepreneur.Id).Returns(existingEntrepreneur);

            context.SaveChangesAsync().Returns(1);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var result = await entrepreneurRepository.UpdateAsync(entrepreneur);

            //  Assert
            await dbSet.Received(2).FindAsync(entrepreneur.Id);

            dbSet.Received(1).Update(entrepreneur);

            await context.Received(1).SaveChangesAsync();

            Assert.NotNull(result);

            Assert.NotSame(entrepreneur, result);

            Assert.Same(existingEntrepreneur, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Entrepreneur existingEntrepreneur = CreateEntrepreneur(1, "Old Kft.", "12345678-1-42");

            Entrepreneur entrepreneur = CreateEntrepreneur(1, "New Kft.", "12345678-1-42");

            dbSet.FindAsync(entrepreneur.Id).Returns(existingEntrepreneur);

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.UpdateAsync(entrepreneur));

            //  Assert
            await dbSet.Received(1).FindAsync(entrepreneur.Id);

            dbSet.Received(1).Update(entrepreneur);

            await context.Received(1).SaveChangesAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int entrepreneurId = 1;

            Entrepreneur existingEntrepreneur = CreateEntrepreneur(entrepreneurId);

            dbSet.FindAsync(entrepreneurId).Returns(existingEntrepreneur);

            context.SaveChangesAsync().Returns(1);

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            DateTime beforeDelete = DateTime.UtcNow;

            //  Act
            var result = await entrepreneurRepository.SoftDeleteAsync(entrepreneurId);

            DateTime afterDelete = DateTime.UtcNow;

            //  Assert
            await dbSet.Received(1).FindAsync(entrepreneurId);

            dbSet.Received(1).Update(existingEntrepreneur);

            await context.Received(1).SaveChangesAsync();

            Assert.True(result);

            dbSet.DidNotReceive().Remove(Arg.Any<Entrepreneur>());

            var entrepreneurAfterDelete = await dbSet.FindAsync(entrepreneurId);

            Assert.NotNull(entrepreneurAfterDelete);

            Assert.True(entrepreneurAfterDelete.IsDeleted);

            Assert.NotNull(entrepreneurAfterDelete.DeletedAt);

            Assert.InRange(entrepreneurAfterDelete.DeletedAt.Value, beforeDelete, afterDelete);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int entrepreneurId = 1;

            Entrepreneur existingEntrepreneur = CreateEntrepreneur(entrepreneurId);

            dbSet.FindAsync(entrepreneurId).Returns(existingEntrepreneur);

            context.SaveChangesAsync().Throws(new Exception("Database error"));

            context.Set<Entrepreneur>().Returns(dbSet);

            var entrepreneurRepository = new EntrepreneurRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurRepository.SoftDeleteAsync(entrepreneurId));

            //  Assert
            await dbSet.Received(1).FindAsync(entrepreneurId);

            dbSet.Received(1).Update(existingEntrepreneur);

            dbSet.DidNotReceive().Remove(Arg.Any<Entrepreneur>());

            await context.Received(1).SaveChangesAsync();

            Assert.Equal("Database error", exception.Message);
        }
    }
}
