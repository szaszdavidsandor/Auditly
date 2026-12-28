using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebApi.Controllers;

namespace Tests.Test
{
    public class EntrepreneurControllerTests
    {
        private IEntrepreneurService entrepreneurService = Substitute.For<IEntrepreneurService>();

        private int entrepreneurId = 1;

        private static EntrepreneurResponse CreateEntrepreneurResponse(int id = 1, int userId = 1, string companyName = "testcompany", int? locationId = null, DateTime? createdAt = null, DateTime? updatedAt = null)
        {
            return new EntrepreneurResponse
            {
                Id = id,
                UserId = userId,
                CompanyName = companyName,
                LocationId = locationId,
                CreatedAt = createdAt ?? DateTime.UtcNow,
                UpdatedAt = updatedAt ?? DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(EntrepreneurResponse expected, EntrepreneurResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<EntrepreneurResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.UserId, actual.UserId);
            Assert.Equal(expected.CompanyName, actual.CompanyName);
            Assert.Equal(expected.LocationId, actual.LocationId);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
            Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
        }

        [Fact]
        public async Task GetAllEntrepreneurs_WhenEntrepreneursExist_ReturnsOkWithEntrepreneurResponses()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var entrepreneurs = new List<EntrepreneurResponse?>
            {
                CreateEntrepreneurResponse(id: 1, userId: 10, companyName: "Company One", locationId: 1),
                CreateEntrepreneurResponse(id: 2, userId: 20, companyName: "Company Two")
            };

            entrepreneurService.GetAllEntrepreneursAsync().Returns(entrepreneurs);

            // Act
            var result = await controller.GetAllEntrepreneurs();

            // Assert
            await entrepreneurService.Received(1).GetAllEntrepreneursAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<EntrepreneurResponse?>>(okResult.Value).ToList();
            Assert.Equal(entrepreneurs.Count, actual.Count);

            for (int i = 0; i < entrepreneurs.Count; i++)
            {
                AssertResponseMatches(entrepreneurs[i]!, actual[i]);
            }
        }

        [Fact]
        public async Task GetAllEntrepreneurs_WhenNoEntrepreneursExist_ReturnsOkWithEmptyList()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            entrepreneurService.GetAllEntrepreneursAsync().Returns(new List<EntrepreneurResponse?>());

            // Act
            var result = await controller.GetAllEntrepreneurs();

            // Assert
            await entrepreneurService.Received(1).GetAllEntrepreneursAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<EntrepreneurResponse?>>(okResult.Value);
            Assert.Empty(actual);
        }

        [Fact]
        public async Task GetAllEntrepreneurs_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            entrepreneurService.GetAllEntrepreneursAsync().ThrowsAsync(new Exception("Service error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAllEntrepreneurs());

            // Assert
            await entrepreneurService.Received(1).GetAllEntrepreneursAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetEntrepreneurById_WhenEntrepreneurExists_ReturnsOkWithEntrepreneurResponse()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var entrepreneur = CreateEntrepreneurResponse(id: entrepreneurId, userId: 10, companyName: "Company One", locationId: 1);

            entrepreneurService.GetEntrepreneurByIdAsync(entrepreneurId).Returns(entrepreneur);

            // Act
            var result = await controller.GetEntrepreneurById(entrepreneurId);

            // Assert
            await entrepreneurService.Received(1).GetEntrepreneurByIdAsync(entrepreneurId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<EntrepreneurResponse>(okResult.Value);
            Assert.Same(entrepreneur, actual);
            AssertResponseMatches(entrepreneur, actual);
        }

        [Fact]
        public async Task GetEntrepreneurById_WhenEntrepreneurDoesNotExist_ReturnsOkWithNull()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            entrepreneurService.GetEntrepreneurByIdAsync(entrepreneurId).Returns((EntrepreneurResponse?)null);

            // Act
            var result = await controller.GetEntrepreneurById(entrepreneurId);

            // Assert
            await entrepreneurService.Received(1).GetEntrepreneurByIdAsync(entrepreneurId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task GetEntrepreneurById_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var expected = new Exception("service failure");
            entrepreneurService.GetEntrepreneurByIdAsync(entrepreneurId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetEntrepreneurById(entrepreneurId));

            // Assert
            Assert.Same(expected, exception);
            await entrepreneurService.Received(1).GetEntrepreneurByIdAsync(entrepreneurId);
        }

        [Fact]
        public async Task CreateEntrepreneur_WithValidRequest_ReturnsCreatedWithEntrepreneurResponse()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new CreateEntrepreneurRequest { UserId = 10, CompanyName = "Company One", TaxNumber = "12345678-1-42", LocationId = 1 };

            var createdEntrepreneur = CreateEntrepreneurResponse(id: 1, userId: 10, companyName: "Company One", locationId: requestDto.LocationId);

            entrepreneurService.CreateEntrepreneurAsync(requestDto).Returns(createdEntrepreneur);

            // Act
            var result = await controller.CreateEntrepreneur(requestDto);

            // Assert
            await entrepreneurService.Received(1).CreateEntrepreneurAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<EntrepreneurResponse>(createdResult.Value);
            Assert.Same(createdEntrepreneur, actual);
            AssertResponseMatches(createdEntrepreneur, actual);
            Assert.Equal(requestDto.LocationId, actual.LocationId);
        }

        [Fact]
        public async Task CreateEntrepreneur_WithoutLocationId_ReturnsCreatedWithEntrepreneurResponseWithNullLocationId()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new CreateEntrepreneurRequest { UserId = 10, CompanyName = "Company One", TaxNumber = "12345678-1-42", LocationId = null };

            var createdEntrepreneur = CreateEntrepreneurResponse(id: 1, userId: 10, companyName: "Company One", locationId: null);

            entrepreneurService.CreateEntrepreneurAsync(requestDto).Returns(createdEntrepreneur);

            // Act
            var result = await controller.CreateEntrepreneur(requestDto);

            // Assert
            await entrepreneurService.Received(1).CreateEntrepreneurAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<EntrepreneurResponse>(createdResult.Value);
            Assert.Same(createdEntrepreneur, actual);
            AssertResponseMatches(createdEntrepreneur, actual);
            Assert.Null(actual.LocationId);
        }

        [Fact]
        public async Task CreateEntrepreneur_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new CreateEntrepreneurRequest { UserId = 10, CompanyName = "Company One", TaxNumber = "12345678-1-42" };

            var expected = new Exception("service failure");
            entrepreneurService.CreateEntrepreneurAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateEntrepreneur(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await entrepreneurService.Received(1).CreateEntrepreneurAsync(requestDto);
        }

        [Fact]
        public async Task UpdateEntrepreneur_WithValidRequest_ReturnsOkWithEntrepreneurResponse()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "New Company", TaxNumber = "87654321-1-42" };

            var updatedEntrepreneur = CreateEntrepreneurResponse(id: entrepreneurId, userId: 10, companyName: "New Company", locationId: 1);

            entrepreneurService.UpdateEntrepreneurAsync(entrepreneurId, requestDto).Returns(updatedEntrepreneur);

            // Act
            var result = await controller.UpdateEntrepreneur(entrepreneurId, requestDto);

            // Assert
            await entrepreneurService.Received(1).UpdateEntrepreneurAsync(entrepreneurId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<EntrepreneurResponse>(okResult.Value);
            Assert.Same(updatedEntrepreneur, actual);
            Assert.Equal(requestDto.CompanyName, actual.CompanyName);
            AssertResponseMatches(updatedEntrepreneur, actual);
        }

        [Fact]
        public async Task UpdateEntrepreneur_WithCompanyNameFieldUpdate_ReturnsUpdatedEntrepreneurResponse()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "New Company", TaxNumber = null };

            var updatedEntrepreneur = CreateEntrepreneurResponse(id: entrepreneurId, userId: 10, companyName: "New Company");

            entrepreneurService.UpdateEntrepreneurAsync(entrepreneurId, requestDto).Returns(updatedEntrepreneur);

            // Act
            var result = await controller.UpdateEntrepreneur(entrepreneurId, requestDto);

            // Assert
            await entrepreneurService.Received(1).UpdateEntrepreneurAsync(entrepreneurId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<EntrepreneurResponse>(okResult.Value);
            AssertResponseMatches(updatedEntrepreneur, actual);
        }

        [Fact]
        public async Task UpdateEntrepreneur_WithTaxNumberFieldUpdate_ReturnsUpdatedEntrepreneurResponse()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new UpdateEntrepreneurRequest { CompanyName = null, TaxNumber = "87654321-1-42" };

            var updatedEntrepreneur = CreateEntrepreneurResponse(id: entrepreneurId, userId: 10, companyName: "Old Company");

            entrepreneurService.UpdateEntrepreneurAsync(entrepreneurId, requestDto).Returns(updatedEntrepreneur);

            // Act
            var result = await controller.UpdateEntrepreneur(entrepreneurId, requestDto);

            // Assert
            await entrepreneurService.Received(1).UpdateEntrepreneurAsync(entrepreneurId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<EntrepreneurResponse>(okResult.Value);
            AssertResponseMatches(updatedEntrepreneur, actual);
        }

        [Fact]
        public async Task UpdateEntrepreneur_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "New Company", TaxNumber = "87654321-1-42" };

            var expected = new Exception("service failure");
            entrepreneurService.UpdateEntrepreneurAsync(entrepreneurId, requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.UpdateEntrepreneur(entrepreneurId, requestDto));

            // Assert
            await entrepreneurService.Received(1).UpdateEntrepreneurAsync(entrepreneurId, requestDto);

            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task SoftDeleteEntrepreneur_WithValidIdAndExistingEntrepreneur_ReturnsNoContent()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            entrepreneurService.SoftDeleteEntrepreneurAsync(entrepreneurId).Returns(true);

            // Act
            var result = await controller.SoftDeleteEntrepreneur(entrepreneurId);

            // Assert
            await entrepreneurService.Received(1).SoftDeleteEntrepreneurAsync(entrepreneurId);

            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task SoftDeleteEntrepreneur_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new EntrepreneurController(entrepreneurService);

            var expected = new Exception("service failure");
            entrepreneurService.SoftDeleteEntrepreneurAsync(entrepreneurId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.SoftDeleteEntrepreneur(entrepreneurId));

            // Assert
            await entrepreneurService.Received(1).SoftDeleteEntrepreneurAsync(entrepreneurId);

            Assert.Same(expected, exception);
        }
    }
}
