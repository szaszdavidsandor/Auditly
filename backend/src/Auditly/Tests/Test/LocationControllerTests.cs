using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebApi.Controllers;

namespace Tests.Test
{
    public class LocationControllerTests
    {
        private ILocationService locationService = Substitute.For<ILocationService>();

        private int locationId = 1;

        private static LocationResponse CreateLocationResponse(int id = 1, string city = "Budapest", string zipCode = "1011", string address = "Fo utca 1", DateTime? createdAt = null)
        {
            return new LocationResponse
            {
                Id = id,
                City = city,
                ZipCode = zipCode,
                Address = address,
                CreatedAt = createdAt ?? DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(LocationResponse expected, LocationResponse? actual)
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
        public async Task GetAllLocations_WhenLocationsExist_ReturnsOkWithLocationResponses()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var locations = new List<LocationResponse?>
            {
                CreateLocationResponse(id: 1, city: "Budapest", zipCode: "1011", address: "Fo utca 1"),
                CreateLocationResponse(id: 2, city: "Debrecen", zipCode: "4024", address: "Piac utca 2")
            };

            locationService.GetAllLocationsAsync().Returns(locations);

            // Act
            var result = await controller.GetAllLocations();

            // Assert
            await locationService.Received(1).GetAllLocationsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<LocationResponse?>>(okResult.Value).ToList();
            Assert.Equal(locations.Count, actual.Count);

            for (int i = 0; i < locations.Count; i++)
            {
                AssertResponseMatches(locations[i]!, actual[i]);
            }
        }

        [Fact]
        public async Task GetAllLocations_WhenNoLocationsExist_ReturnsOkWithEmptyList()
        {
            // Arrange
            var controller = new LocationController(locationService);

            locationService.GetAllLocationsAsync().Returns(new List<LocationResponse?>());

            // Act
            var result = await controller.GetAllLocations();

            // Assert
            await locationService.Received(1).GetAllLocationsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<LocationResponse?>>(okResult.Value);
            Assert.Empty(actual);
        }

        [Fact]
        public async Task GetAllLocations_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new LocationController(locationService);

            locationService.GetAllLocationsAsync().ThrowsAsync(new Exception("Service error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAllLocations());

            // Assert
            await locationService.Received(1).GetAllLocationsAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetLocationById_WhenLocationExists_ReturnsOkWithLocationResponse()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var location = CreateLocationResponse(id: locationId);

            locationService.GetLocationByIdAsync(locationId).Returns(location);

            // Act
            var result = await controller.GetLocationById(locationId);

            // Assert
            await locationService.Received(1).GetLocationByIdAsync(locationId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<LocationResponse>(okResult.Value);
            Assert.Same(location, actual);
            AssertResponseMatches(location, actual);
        }

        [Fact]
        public async Task GetLocationById_WhenLocationDoesNotExist_ReturnsOkWithNull()
        {
            // Arrange
            var controller = new LocationController(locationService);

            locationService.GetLocationByIdAsync(locationId).Returns((LocationResponse?)null);

            // Act
            var result = await controller.GetLocationById(locationId);

            // Assert
            await locationService.Received(1).GetLocationByIdAsync(locationId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task GetLocationById_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var expected = new Exception("service failure");
            locationService.GetLocationByIdAsync(locationId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetLocationById(locationId));

            // Assert
            Assert.Same(expected, exception);
            await locationService.Received(1).GetLocationByIdAsync(locationId);
        }

        [Fact]
        public async Task CreateLocation_WithValidRequest_ReturnsCreatedWithLocationResponse()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new CreateLocationRequest { City = "Budapest", ZipCode = "1011", Address = "Fo utca 1" };

            var createdLocation = CreateLocationResponse(id: 1, city: "Budapest", zipCode: "1011", address: "Fo utca 1");

            locationService.CreateLocationAsync(requestDto).Returns(createdLocation);

            // Act
            var result = await controller.CreateLocation(requestDto);

            // Assert
            await locationService.Received(1).CreateLocationAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<LocationResponse>(createdResult.Value);
            Assert.Same(createdLocation, actual);
            AssertResponseMatches(createdLocation, actual);
        }

        [Fact]
        public async Task CreateLocation_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new CreateLocationRequest { City = "Budapest", ZipCode = "1011", Address = "Fo utca 1" };

            var expected = new Exception("service failure");
            locationService.CreateLocationAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateLocation(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await locationService.Received(1).CreateLocationAsync(requestDto);
        }

        [Fact]
        public async Task UpdateLocation_WithValidRequest_ReturnsOkWithLocationResponse()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new UpdateLocationRequest { City = "Debrecen", ZipCode = "4024", Address = "Piac utca 2" };

            var updatedLocation = CreateLocationResponse(id: locationId, city: "Debrecen", zipCode: "4024", address: "Piac utca 2");

            locationService.UpdateLocationAsync(locationId, requestDto).Returns(updatedLocation);

            // Act
            var result = await controller.UpdateLocation(locationId, requestDto);

            // Assert
            await locationService.Received(1).UpdateLocationAsync(locationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<LocationResponse>(okResult.Value);
            Assert.Same(updatedLocation, actual);
            Assert.Equal(requestDto.City, actual.City);
            AssertResponseMatches(updatedLocation, actual);
        }

        [Fact]
        public async Task UpdateLocation_WithCityFieldUpdate_ReturnsUpdatedLocationResponse()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new UpdateLocationRequest { City = "Debrecen", ZipCode = null, Address = null };

            var updatedLocation = CreateLocationResponse(id: locationId, city: "Debrecen");

            locationService.UpdateLocationAsync(locationId, requestDto).Returns(updatedLocation);

            // Act
            var result = await controller.UpdateLocation(locationId, requestDto);

            // Assert
            await locationService.Received(1).UpdateLocationAsync(locationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<LocationResponse>(okResult.Value);
            AssertResponseMatches(updatedLocation, actual);
        }

        [Fact]
        public async Task UpdateLocation_WithZipCodeFieldUpdate_ReturnsUpdatedLocationResponse()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new UpdateLocationRequest { City = null, ZipCode = "4024", Address = null };

            var updatedLocation = CreateLocationResponse(id: locationId, zipCode: "4024");

            locationService.UpdateLocationAsync(locationId, requestDto).Returns(updatedLocation);

            // Act
            var result = await controller.UpdateLocation(locationId, requestDto);

            // Assert
            await locationService.Received(1).UpdateLocationAsync(locationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<LocationResponse>(okResult.Value);
            AssertResponseMatches(updatedLocation, actual);
        }

        [Fact]
        public async Task UpdateLocation_WithAddressFieldUpdate_ReturnsUpdatedLocationResponse()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new UpdateLocationRequest { City = null, ZipCode = null, Address = "Piac utca 2" };

            var updatedLocation = CreateLocationResponse(id: locationId, address: "Piac utca 2");

            locationService.UpdateLocationAsync(locationId, requestDto).Returns(updatedLocation);

            // Act
            var result = await controller.UpdateLocation(locationId, requestDto);

            // Assert
            await locationService.Received(1).UpdateLocationAsync(locationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<LocationResponse>(okResult.Value);
            AssertResponseMatches(updatedLocation, actual);
        }

        [Fact]
        public async Task UpdateLocation_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var requestDto = new UpdateLocationRequest { City = "Debrecen", ZipCode = "4024", Address = "Piac utca 2" };

            var expected = new Exception("service failure");
            locationService.UpdateLocationAsync(locationId, requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.UpdateLocation(locationId, requestDto));

            // Assert
            await locationService.Received(1).UpdateLocationAsync(locationId, requestDto);

            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task SoftDeleteLocation_WithValidIdAndExistingLocation_ReturnsNoContent()
        {
            // Arrange
            var controller = new LocationController(locationService);

            locationService.SoftDeleteLocationAsync(locationId).Returns(true);

            // Act
            var result = await controller.SoftDeleteLocation(locationId);

            // Assert
            await locationService.Received(1).SoftDeleteLocationAsync(locationId);

            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task SoftDeleteLocation_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new LocationController(locationService);

            var expected = new Exception("service failure");
            locationService.SoftDeleteLocationAsync(locationId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.SoftDeleteLocation(locationId));

            // Assert
            await locationService.Received(1).SoftDeleteLocationAsync(locationId);

            Assert.Same(expected, exception);
        }
    }
}
