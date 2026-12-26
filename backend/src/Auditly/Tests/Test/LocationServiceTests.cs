using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Application.Services;
using Domain.Interface;
using Domain.Model;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class LocationServiceTests
    {
        private ILocationRepository locationRepository = Substitute.For<ILocationRepository>();

        private static Location CreateLocation(int id = 1, string city = "Budapest", string zipCode = "1011", string address = "Fo utca 1")
        {
            return new Location
            {
                Id = id,
                City = city,
                ZipCode = zipCode,
                Address = address,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(Location expected, LocationResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<LocationResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.City, actual.City);
            Assert.Equal(expected.ZipCode, actual.ZipCode);
            Assert.Equal(expected.Address, actual.Address);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllLocationsAsync_ReturnsListOfLocationResponse()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var locations = new List<Location>
            {
                CreateLocation(1, "Budapest", "1011", "Fo utca 1"),
                CreateLocation(2, "Debrecen", "4025", "Piac utca 2")
            };

            locationRepository.GetAllAsync().Returns(locations);

            // Act
            var result = await locationService.GetAllLocationsAsync();
            var actual = result.ToList();

            // Assert
            await locationRepository.Received(1).GetAllAsync();

            Assert.IsAssignableFrom<IEnumerable<LocationResponse?>>(result);
            Assert.Equal(locations.Count, actual.Count);

            for (int i = 0; i < locations.Count; i++)
                AssertResponseMatches(locations[i], actual[i]);
        }

        [Fact]
        public async Task GetAllLocationsAsync_WhenNoLocationsExist_ReturnsEmptyList()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            locationRepository.GetAllAsync().Returns(new List<Location>());

            // Act
            var result = await locationService.GetAllLocationsAsync();

            // Assert
            await locationRepository.Received(1).GetAllAsync();
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<LocationResponse>>(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllLocationsAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            locationRepository.GetAllAsync().Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationService.GetAllLocationsAsync());

            // Assert
            await locationRepository.Received(1).GetAllAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetLocationByIdAsync_WithValidId_ReturnsLocationResponse()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var location = CreateLocation();

            int locationId = 1;

            locationRepository.GetByIdAsync(locationId).Returns(location);

            // Act
            var result = await locationService.GetLocationByIdAsync(locationId);

            // Assert
            await locationRepository.Received(1).GetByIdAsync(locationId);

            AssertResponseMatches(location, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetLocationByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.GetLocationByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await locationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetLocationByIdAsync_WhenLocationNotFound_ThrowsNotFound()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 99;

            locationRepository.GetByIdAsync(id).Returns((Location?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.GetLocationByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetLocationByIdAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            locationRepository.GetByIdAsync(1).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationService.GetLocationByIdAsync(1));

            // Assert
            await locationRepository.Received(1).GetByIdAsync(1);

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task CreateLocationAsync_WithValidRequest_ReturnsLocationResponse()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var requestDto = new CreateLocationRequest
            {
                City = "Budapest",
                ZipCode = "1011",
                Address = "Fo utca 1"
            };

            var createdLocation = CreateLocation(1, requestDto.City, requestDto.ZipCode, requestDto.Address);

            locationRepository.AddAsync(Arg.Any<Location>()).Returns(createdLocation);

            // Act
            var result = await locationService.CreateLocationAsync(requestDto);

            // Assert
            await locationRepository.Received(1).AddAsync(Arg.Any<Location>());

            AssertResponseMatches(createdLocation, result);
        }

        public static TheoryData<CreateLocationRequest?> InvalidCreateLocationRequests = new TheoryData<CreateLocationRequest?>
        {
            null,
            new CreateLocationRequest { City = null!, ZipCode = "1011", Address = "Fo utca 1" },
            new CreateLocationRequest { City = "", ZipCode = "1011", Address = "Fo utca 1" },
            new CreateLocationRequest { City = " ", ZipCode = "1011", Address = "Fo utca 1" },
            new CreateLocationRequest { City = "Budapest", ZipCode = null!, Address = "Fo utca 1" },
            new CreateLocationRequest { City = "Budapest", ZipCode = "", Address = "Fo utca 1" },
            new CreateLocationRequest { City = "Budapest", ZipCode = "\t", Address = "Fo utca 1" },
            new CreateLocationRequest { City = "Budapest", ZipCode = "1011", Address = null! },
            new CreateLocationRequest { City = "Budapest", ZipCode = "1011", Address = "" },
            new CreateLocationRequest { City = "Budapest", ZipCode = "1011", Address = "\n" }
        };

        [Theory]
        [MemberData(nameof(InvalidCreateLocationRequests))]
        public async Task CreateLocationAsync_WithInvalidFields_ThrowsInvalidArgument(CreateLocationRequest? requestDto)
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.CreateLocationAsync(requestDto!));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await locationRepository.DidNotReceive().AddAsync(Arg.Any<Location>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateLocationAsync_WhenAddAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var requestDto = new CreateLocationRequest
            {
                City = "Budapest",
                ZipCode = "1011",
                Address = "Fo utca 1"
            };

            locationRepository.AddAsync(Arg.Any<Location>()).Returns((Location?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.CreateLocationAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await locationRepository.Received(1).AddAsync(Arg.Any<Location>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateLocationAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var requestDto = new CreateLocationRequest
            {
                City = "Budapest",
                ZipCode = "1011",
                Address = "Fo utca 1"
            };

            locationRepository.AddAsync(Arg.Any<Location>()).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationService.CreateLocationAsync(requestDto));

            // Assert
            await locationRepository.Received(1).AddAsync(Arg.Any<Location>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateLocationAsync_WithValidIdAndRequest_ReturnsLocationResponse()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;
            var existing = CreateLocation(id, "Budapest", "1011", "Fo utca 1");

            var requestDto = new UpdateLocationRequest
            {
                City = "Debrecen",
                ZipCode = "4025",
                Address = "Piac utca 2"
            };

            locationRepository.GetByIdAsync(id).Returns(existing);
            locationRepository.UpdateAsync(Arg.Any<Location>()).Returns(callInfo => callInfo.Arg<Location>());

            // Act
            var result = await locationService.UpdateLocationAsync(id, requestDto);

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.Received(1).UpdateAsync(Arg.Is<Location>(l =>
                l.City == "Debrecen" && l.ZipCode == "4025" && l.Address == "Piac utca 2"));

            Assert.NotNull(result);
            Assert.IsType<LocationResponse>(result);
            Assert.Equal(id, result.Id);
            Assert.Equal(requestDto.City, result.City);
            Assert.Equal(requestDto.ZipCode, result.ZipCode);
            Assert.Equal(requestDto.Address, result.Address);
        }

        [Fact]
        public async Task UpdateLocationAsync_WithCityOnly_UpdatesOnlyCity()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;
            var existing = CreateLocation(id, "Budapest", "1011", "Fo utca 1");

            var requestDto = new UpdateLocationRequest { City = "Debrecen" };

            locationRepository.GetByIdAsync(id).Returns(existing);
            locationRepository.UpdateAsync(Arg.Any<Location>()).Returns(callInfo => callInfo.Arg<Location>());

            // Act
            var result = await locationService.UpdateLocationAsync(id, requestDto);

            // Assert
            await locationRepository.Received(1).UpdateAsync(Arg.Is<Location>(l =>
                l.City == "Debrecen" && l.ZipCode == "1011" && l.Address == "Fo utca 1"));

            Assert.NotNull(result);
            Assert.Equal("Debrecen", result.City);
            Assert.Equal("1011", result.ZipCode);
            Assert.Equal("Fo utca 1", result.Address);
        }

        [Fact]
        public async Task UpdateLocationAsync_WithZipCodeOnly_UpdatesOnlyZipCode()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;
            var existing = CreateLocation(id, "Budapest", "1011", "Fo utca 1");

            var requestDto = new UpdateLocationRequest { ZipCode = "4025" };

            locationRepository.GetByIdAsync(id).Returns(existing);
            locationRepository.UpdateAsync(Arg.Any<Location>()).Returns(callInfo => callInfo.Arg<Location>());

            // Act
            var result = await locationService.UpdateLocationAsync(id, requestDto);

            // Assert
            await locationRepository.Received(1).UpdateAsync(Arg.Is<Location>(l =>
                l.City == "Budapest" && l.ZipCode == "4025" && l.Address == "Fo utca 1"));

            Assert.NotNull(result);
            Assert.Equal("Budapest", result.City);
            Assert.Equal("4025", result.ZipCode);
        }

        [Fact]
        public async Task UpdateLocationAsync_WithAddressOnly_UpdatesOnlyAddress()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;
            var existing = CreateLocation(id, "Budapest", "1011", "Fo utca 1");

            var requestDto = new UpdateLocationRequest { Address = "Piac utca 2" };

            locationRepository.GetByIdAsync(id).Returns(existing);
            locationRepository.UpdateAsync(Arg.Any<Location>()).Returns(callInfo => callInfo.Arg<Location>());

            // Act
            var result = await locationService.UpdateLocationAsync(id, requestDto);

            // Assert
            await locationRepository.Received(1).UpdateAsync(Arg.Is<Location>(l =>
                l.City == "Budapest" && l.ZipCode == "1011" && l.Address == "Piac utca 2"));

            Assert.NotNull(result);
            Assert.Equal("Budapest", result.City);
            Assert.Equal("Piac utca 2", result.Address);
        }

        [Fact]
        public async Task UpdateLocationAsync_WhenNoValuesProvided_ReturnsNull()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var requestDto = new UpdateLocationRequest
            {
                City = null,
                ZipCode = null,
                Address = null
            };

            // Act
            var result = await locationService.UpdateLocationAsync(1, requestDto);

            // Assert
            await locationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await locationRepository.DidNotReceive().UpdateAsync(Arg.Any<Location>());

            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task UpdateLocationAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            var requestDto = new UpdateLocationRequest { City = "Debrecen" };

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.UpdateLocationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await locationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await locationRepository.DidNotReceive().UpdateAsync(Arg.Any<Location>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        public static TheoryData<UpdateLocationRequest> InvalidUpdateLocationRequests = new TheoryData<UpdateLocationRequest>
        {
            new UpdateLocationRequest { City = "", ZipCode = null, Address = null },
            new UpdateLocationRequest { City = " ", ZipCode = null, Address = null },
            new UpdateLocationRequest { City = null, ZipCode = "", Address = null },
            new UpdateLocationRequest { City = null, ZipCode = "\n", Address = null },
            new UpdateLocationRequest { City = null, ZipCode = null, Address = "" },
            new UpdateLocationRequest { City = null, ZipCode = null, Address = "\t" },
            new UpdateLocationRequest { City = "Debrecen", ZipCode = " ", Address = "Piac utca 2" },
            new UpdateLocationRequest { City = "Debrecen", ZipCode = "4025", Address = " " }
        };

        [Theory]
        [MemberData(nameof(InvalidUpdateLocationRequests))]
        public async Task UpdateLocationAsync_WithInvalidFields_ThrowsInvalidArgument(UpdateLocationRequest requestDto)
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.UpdateLocationAsync(1, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await locationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await locationRepository.DidNotReceive().UpdateAsync(Arg.Any<Location>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateLocationAsync_WhenLocationNotFound_ThrowsNotFound()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 99;
            var requestDto = new UpdateLocationRequest { City = "Debrecen" };

            locationRepository.GetByIdAsync(id).Returns((Location?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.UpdateLocationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.DidNotReceive().UpdateAsync(Arg.Any<Location>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateLocationAsync_WhenUpdateAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;
            var existing = CreateLocation(id);
            var requestDto = new UpdateLocationRequest { City = "Debrecen" };

            locationRepository.GetByIdAsync(id).Returns(existing);
            locationRepository.UpdateAsync(Arg.Any<Location>()).Returns((Location?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.UpdateLocationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await locationRepository.Received(1).UpdateAsync(Arg.Any<Location>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateLocationAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;
            var requestDto = new UpdateLocationRequest { City = "Debrecen" };

            locationRepository.GetByIdAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationService.UpdateLocationAsync(id, requestDto));

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.DidNotReceive().UpdateAsync(Arg.Any<Location>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteLocationAsync_WithValidIdAndExistingLocation_ReturnsTrue()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;

            locationRepository.GetByIdAsync(id).Returns(CreateLocation(id));
            locationRepository.SoftDeleteAsync(id).Returns(true);

            // Act
            var result = await locationService.SoftDeleteLocationAsync(id);

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.Received(1).SoftDeleteAsync(id);

            Assert.True(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteLocationAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.SoftDeleteLocationAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await locationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await locationRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteLocationAsync_WhenLocationNotFound_ThrowsNotFound()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 99;

            locationRepository.GetByIdAsync(id).Returns((Location?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.SoftDeleteLocationAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteLocationAsync_WhenLocationIsAlreadyDeleted_ThrowsRecordAlreadyDeleted()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;

            var location = CreateLocation(id);
            location.IsDeleted = true;

            locationRepository.GetByIdAsync(id).Returns(location);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => locationService.SoftDeleteLocationAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteLocationAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var locationService = new LocationService(locationRepository);

            int id = 1;

            locationRepository.GetByIdAsync(id).Returns(CreateLocation(id));
            locationRepository.SoftDeleteAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => locationService.SoftDeleteLocationAsync(id));

            // Assert
            await locationRepository.Received(1).GetByIdAsync(id);

            await locationRepository.Received(1).SoftDeleteAsync(id);

            Assert.Equal("Database error", exception.Message);
        }
    }
}
