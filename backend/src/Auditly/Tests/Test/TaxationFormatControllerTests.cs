using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebApi.Controllers;

namespace Tests.Test
{
    public class TaxationFormatControllerTests
    {
        private ITaxationFormatService taxationFormatService = Substitute.For<ITaxationFormatService>();

        private int taxationFormatId = 1;

        private static TaxationFormatResponse CreateTaxationFormatResponse(int id = 1, string name = "Flat-rate tax", string? description = "Flat-rate taxation", DateTime? createdAt = null)
        {
            return new TaxationFormatResponse
            {
                Id = id,
                Name = name,
                Description = description,
                CreatedAt = createdAt ?? DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(TaxationFormatResponse expected, TaxationFormatResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<TaxationFormatResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllTaxationFormats_WhenTaxationFormatsExist_ReturnsOkWithTaxationFormatResponses()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var taxationFormats = new List<TaxationFormatResponse?>
            {
                CreateTaxationFormatResponse(id: 1, name: "Flat-rate tax", description: "Flat-rate taxation"),
                CreateTaxationFormatResponse(id: 2, name: "KATA", description: "Fixed-rate tax for small taxpayers")
            };

            taxationFormatService.GetAllTaxationFormatsAsync().Returns(taxationFormats);

            // Act
            var result = await controller.GetAllTaxationFormats();

            // Assert
            await taxationFormatService.Received(1).GetAllTaxationFormatsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<TaxationFormatResponse?>>(okResult.Value).ToList();
            Assert.Equal(taxationFormats.Count, actual.Count);

            for (int i = 0; i < taxationFormats.Count; i++)
            {
                AssertResponseMatches(taxationFormats[i]!, actual[i]);
            }
        }

        [Fact]
        public async Task GetAllTaxationFormats_WhenNoTaxationFormatsExist_ReturnsOkWithEmptyList()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            taxationFormatService.GetAllTaxationFormatsAsync().Returns(new List<TaxationFormatResponse?>());

            // Act
            var result = await controller.GetAllTaxationFormats();

            // Assert
            await taxationFormatService.Received(1).GetAllTaxationFormatsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<TaxationFormatResponse?>>(okResult.Value);
            Assert.Empty(actual);
        }

        [Fact]
        public async Task GetAllTaxationFormats_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            taxationFormatService.GetAllTaxationFormatsAsync().ThrowsAsync(new Exception("Service error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAllTaxationFormats());

            // Assert
            await taxationFormatService.Received(1).GetAllTaxationFormatsAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetTaxationFormatById_WhenTaxationFormatExists_ReturnsOkWithTaxationFormatResponse()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var taxationFormat = CreateTaxationFormatResponse(id: taxationFormatId);

            taxationFormatService.GetTaxationFormatByIdAsync(taxationFormatId).Returns(taxationFormat);

            // Act
            var result = await controller.GetTaxationFormatById(taxationFormatId);

            // Assert
            await taxationFormatService.Received(1).GetTaxationFormatByIdAsync(taxationFormatId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<TaxationFormatResponse>(okResult.Value);
            Assert.Same(taxationFormat, actual);
            AssertResponseMatches(taxationFormat, actual);
        }

        [Fact]
        public async Task GetTaxationFormatById_WhenTaxationFormatDoesNotExist_ReturnsOkWithNull()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            taxationFormatService.GetTaxationFormatByIdAsync(taxationFormatId).Returns((TaxationFormatResponse?)null);

            // Act
            var result = await controller.GetTaxationFormatById(taxationFormatId);

            // Assert
            await taxationFormatService.Received(1).GetTaxationFormatByIdAsync(taxationFormatId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task GetTaxationFormatById_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var expected = new Exception("service failure");
            taxationFormatService.GetTaxationFormatByIdAsync(taxationFormatId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetTaxationFormatById(taxationFormatId));

            // Assert
            Assert.Same(expected, exception);
            await taxationFormatService.Received(1).GetTaxationFormatByIdAsync(taxationFormatId);
        }

        [Fact]
        public async Task CreateTaxationFormat_WithValidRequest_ReturnsCreatedWithTaxationFormatResponse()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var requestDto = new CreateTaxationFormatRequest { Name = "Flat-rate tax", Description = "Flat-rate taxation" };

            var createdTaxationFormat = CreateTaxationFormatResponse(id: 1, name: "Flat-rate tax", description: "Flat-rate taxation");

            taxationFormatService.CreateTaxationFormatAsync(requestDto).Returns(createdTaxationFormat);

            // Act
            var result = await controller.CreateTaxationFormat(requestDto);

            // Assert
            await taxationFormatService.Received(1).CreateTaxationFormatAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<TaxationFormatResponse>(createdResult.Value);
            Assert.Same(createdTaxationFormat, actual);
            AssertResponseMatches(createdTaxationFormat, actual);
        }

        [Fact]
        public async Task CreateTaxationFormat_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var requestDto = new CreateTaxationFormatRequest { Name = "Flat-rate tax", Description = "Flat-rate taxation" };

            var expected = new Exception("service failure");
            taxationFormatService.CreateTaxationFormatAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateTaxationFormat(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await taxationFormatService.Received(1).CreateTaxationFormatAsync(requestDto);
        }

        [Fact]
        public async Task UpdateTaxationFormat_WithValidRequest_ReturnsOkWithTaxationFormatResponse()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA", Description = "Fixed-rate tax for small taxpayers" };

            var updatedTaxationFormat = CreateTaxationFormatResponse(id: taxationFormatId, name: "KATA", description: "Fixed-rate tax for small taxpayers");

            taxationFormatService.UpdateTaxationFormatAsync(taxationFormatId, requestDto).Returns(updatedTaxationFormat);

            // Act
            var result = await controller.UpdateTaxationFormat(taxationFormatId, requestDto);

            // Assert
            await taxationFormatService.Received(1).UpdateTaxationFormatAsync(taxationFormatId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<TaxationFormatResponse>(okResult.Value);
            Assert.Same(updatedTaxationFormat, actual);
            Assert.Equal(requestDto.Name, actual.Name);
            AssertResponseMatches(updatedTaxationFormat, actual);
        }

        [Fact]
        public async Task UpdateTaxationFormat_WithNameFieldUpdate_ReturnsUpdatedTaxationFormatResponse()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA", Description = null };

            var updatedTaxationFormat = CreateTaxationFormatResponse(id: taxationFormatId, name: "KATA");

            taxationFormatService.UpdateTaxationFormatAsync(taxationFormatId, requestDto).Returns(updatedTaxationFormat);

            // Act
            var result = await controller.UpdateTaxationFormat(taxationFormatId, requestDto);

            // Assert
            await taxationFormatService.Received(1).UpdateTaxationFormatAsync(taxationFormatId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<TaxationFormatResponse>(okResult.Value);
            AssertResponseMatches(updatedTaxationFormat, actual);
        }

        [Fact]
        public async Task UpdateTaxationFormat_WithDescriptionFieldUpdate_ReturnsUpdatedTaxationFormatResponse()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var requestDto = new UpdateTaxationFormatRequest { Name = null, Description = "Fixed-rate tax for small taxpayers" };

            var updatedTaxationFormat = CreateTaxationFormatResponse(id: taxationFormatId, description: "Fixed-rate tax for small taxpayers");

            taxationFormatService.UpdateTaxationFormatAsync(taxationFormatId, requestDto).Returns(updatedTaxationFormat);

            // Act
            var result = await controller.UpdateTaxationFormat(taxationFormatId, requestDto);

            // Assert
            await taxationFormatService.Received(1).UpdateTaxationFormatAsync(taxationFormatId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<TaxationFormatResponse>(okResult.Value);
            AssertResponseMatches(updatedTaxationFormat, actual);
        }

        [Fact]
        public async Task UpdateTaxationFormat_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA", Description = "Fixed-rate tax for small taxpayers" };

            var expected = new Exception("service failure");
            taxationFormatService.UpdateTaxationFormatAsync(taxationFormatId, requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.UpdateTaxationFormat(taxationFormatId, requestDto));

            // Assert
            await taxationFormatService.Received(1).UpdateTaxationFormatAsync(taxationFormatId, requestDto);

            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task SoftDeleteTaxationFormat_WithValidIdAndExistingTaxationFormat_ReturnsNoContent()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            taxationFormatService.SoftDeleteTaxationFormatAsync(taxationFormatId).Returns(true);

            // Act
            var result = await controller.SoftDeleteTaxationFormat(taxationFormatId);

            // Assert
            await taxationFormatService.Received(1).SoftDeleteTaxationFormatAsync(taxationFormatId);

            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task SoftDeleteTaxationFormat_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new TaxationFormatController(taxationFormatService);

            var expected = new Exception("service failure");
            taxationFormatService.SoftDeleteTaxationFormatAsync(taxationFormatId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.SoftDeleteTaxationFormat(taxationFormatId));

            // Assert
            await taxationFormatService.Received(1).SoftDeleteTaxationFormatAsync(taxationFormatId);

            Assert.Same(expected, exception);
        }
    }
}
