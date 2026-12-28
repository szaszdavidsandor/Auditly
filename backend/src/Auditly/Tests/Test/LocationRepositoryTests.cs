using Domain.Model;
using Infrastructure.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System.Linq.Expressions;

namespace Tests.Test
{
    public class LocationRepositoryTests : RepositoryTestBase<Location>
    {
        public LocationRepositoryTests() : base((context, dbSet) => context.Locations = dbSet)
        {
        }

        private static Location CreateLocation(
            int id = 1,
            string city = "Budapest",
            string zipCode = "1011",
            string address = "Fo utca 1.")
        {
            return new Location
            {
                Id = id,
                City = city,
                ZipCode = zipCode,
                Address = address,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                DeletedAt = null
            };
        }

        private static void AssertResponseMatches(Location expected, Location? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<Location>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.City, actual.City);
            Assert.Equal(expected.ZipCode, actual.ZipCode);
            Assert.Equal(expected.Address, actual.Address);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfLocations()
        {
            //  Arrange
            Location location = CreateLocation(1, "Budapest", "1011", "Fo utca 1.");
            Location location2 = CreateLocation(2, "Debrecen", "4025", "Piac utca 2.");

            var locations = new List<Location> { location, location2 };

            IAsyncEnumerator<Location> rowEnumerator = locations.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.GetAllAsync();

            var actualLocations = result.ToList();

            //  Assert
            Assert.Equal("get_all_locations()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsAssignableFrom<IEnumerable<Location>>(result);

            Assert.Equal(locations.Count, actualLocations.Count);

            for (int i = 0; i < locations.Count; i++)
                AssertResponseMatches(locations[i], actualLocations[i]);
        }

        [Fact]
        public async Task GetAllAsync_WhenNoLocationsExist_ReturnsEmptyList()
        {
            //  Arrange

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.GetAllAsync();

            var actualLocations = result.ToList();

            //  Assert
            Assert.Equal("get_all_locations()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Location>>(result);
            Assert.Empty(actualLocations);
        }

        [Fact]
        public async Task GetAllAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var locationRepository = new LocationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationRepository.GetAllAsync());

            //  Assert
            Assert.Equal("get_all_locations()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsLocation()
        {
            //  Arrange
            int locationId = 1;

            Location location = CreateLocation(locationId);

            var rows = new List<Location> { location };
            IAsyncEnumerator<Location> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.GetByIdAsync(locationId);

            //  Assert
            Assert.Equal("get_location_by_id()", CalledFunctionName(fromSqlProvider));

            AssertResponseMatches(location, result);
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
        {
            //  Arrange
            int locationId = 99;

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.GetByIdAsync(locationId);

            //  Assert
            Assert.Equal("get_location_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int locationId = 1;

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var locationRepository = new LocationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationRepository.GetByIdAsync(locationId));

            //  Assert
            Assert.Equal("get_location_by_id()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task AddAsync_WithValidLocation_ReturnsLocation()
        {
            //  Arrange
            Location location = new Location
            {
                City = "Budapest",
                ZipCode = "1011",
                Address = "Fo utca 1."
            };

            Location createdLocation = new Location
            {
                Id = 1,
                City = location.City,
                ZipCode = location.ZipCode,
                Address = location.Address
            };

            var rows = new List<Location> { createdLocation };
            IAsyncEnumerator<Location> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.AddAsync(location);

            //  Assert
            Assert.Equal("add_location()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.IsType<Location>(result);

            Assert.NotSame(location, result);

            Assert.Equal(createdLocation.Id, result.Id);
            Assert.Equal(location.City, result.City);
            Assert.Equal(location.ZipCode, result.ZipCode);
            Assert.Equal(location.Address, result.Address);
        }

        [Fact]
        public async Task AddAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Location location = new Location
            {
                City = "Budapest",
                ZipCode = "1011",
                Address = "Fo utca 1."
            };

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var locationRepository = new LocationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationRepository.AddAsync(location));

            //  Assert
            Assert.Equal("add_location()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WithValidLocation_ReturnsLocation()
        {
            //  Arrange
            Location existingLocation = CreateLocation(1, "Budapest", "1011", "Fo utca 1.");

            Location location = CreateLocation(1, "Debrecen", "4025", "Piac utca 2.");

            var rows = new List<Location> { existingLocation };
            IAsyncEnumerator<Location> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.UpdateAsync(location);

            //  Assert
            Assert.Equal("update_location()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(location, result);

            AssertResponseMatches(existingLocation, result);
        }

        [Fact]
        public async Task UpdateAsync_WithCityFieldUpdate_ReturnsUpdatedLocation()
        {
            //  Arrange
            Location existingLocation = CreateLocation(1, "Budapest", "1011", "Fo utca 1.");

            Location location = CreateLocation(1, "Debrecen");

            var rows = new List<Location> { existingLocation };
            IAsyncEnumerator<Location> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.UpdateAsync(location);

            //  Assert
            Assert.Equal("update_location()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(location, result);

            AssertResponseMatches(existingLocation, result);
        }

        [Fact]
        public async Task UpdateAsync_WithZipCodeFieldUpdate_ReturnsUpdatedLocation()
        {
            //  Arrange
            Location existingLocation = CreateLocation(1, "Budapest", "1011", "Fo utca 1.");

            Location location = new Location
            {
                Id = 1,
                ZipCode = "4025"
            };

            var rows = new List<Location> { existingLocation };
            IAsyncEnumerator<Location> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.UpdateAsync(location);

            //  Assert
            Assert.Equal("update_location()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(location, result);

            AssertResponseMatches(existingLocation, result);
        }

        [Fact]
        public async Task UpdateAsync_WithAddressFieldUpdate_ReturnsUpdatedLocation()
        {
            //  Arrange
            Location existingLocation = CreateLocation(1, "Budapest", "1011", "Fo utca 1.");

            Location location = new Location
            {
                Id = 1,
                Address = "Piac utca 2."
            };

            var rows = new List<Location> { existingLocation };
            IAsyncEnumerator<Location> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            dbSetRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.UpdateAsync(location);

            //  Assert
            Assert.Equal("update_location()", CalledFunctionName(fromSqlProvider));

            Assert.NotNull(result);

            Assert.NotSame(location, result);

            AssertResponseMatches(existingLocation, result);
        }

        [Fact]
        public async Task UpdateAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            Location location = CreateLocation(1, "Debrecen", "4025", "Piac utca 2.");

            dbSetRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var locationRepository = new LocationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationRepository.UpdateAsync(location));

            //  Assert
            Assert.Equal("update_location()", CalledFunctionName(fromSqlProvider));

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAsync_WithValidId_ReturnsTrue()
        {
            //  Arrange
            int locationId = 1;

            var rows = new List<bool> { true };
            IAsyncEnumerator<bool> rowEnumerator = rows.ToAsyncEnumerable().GetAsyncEnumerator();

            boolQueryRows.GetAsyncEnumerator().Returns(rowEnumerator);

            var locationRepository = new LocationRepository(context);

            //  Act
            var result = await locationRepository.SoftDeleteAsync(locationId);

            //  Assert
            Assert.Equal("soft_delete_location()", CalledFunctionName(sqlQueryProvider));

            Assert.True(result);
        }

        [Fact]
        public async Task SoftDeleteAsync_WhenDatabaseThrowsException_PropagatesException()
        {
            //  Arrange
            int locationId = 1;

            boolQueryRows.GetAsyncEnumerator().Throws(new Exception("Database error"));

            var locationRepository = new LocationRepository(context);

            //  Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationRepository.SoftDeleteAsync(locationId));

            //  Assert
            Assert.Equal("soft_delete_location()", CalledFunctionName(sqlQueryProvider));

            Assert.Equal("Database error", exception.Message);
        }
    }
}
