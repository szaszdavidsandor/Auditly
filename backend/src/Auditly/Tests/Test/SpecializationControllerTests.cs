using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebApi.Controllers;

namespace Tests.Test
{
    public class SpecializationControllerTests
    {
        private ISpecializationService specializationService = Substitute.For<ISpecializationService>();

        private int specializationId = 1;

        private static SpecializationResponse CreateSpecializationResponse(int id = 1, string name = "Tax Consulting", string? description = "Tax related consulting services", DateTime? createdAt = null)
        {
            return new SpecializationResponse
            {
                Id = id,
                Name = name,
                Description = description,
                CreatedAt = createdAt ?? DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(SpecializationResponse expected, SpecializationResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<SpecializationResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllSpecializations_WhenSpecializationsExist_ReturnsOkWithSpecializationResponses()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var specializations = new List<SpecializationResponse?>
            {
                CreateSpecializationResponse(id: 1, name: "Tax Consulting", description: "Tax related consulting services"),
                CreateSpecializationResponse(id: 2, name: "Payroll", description: "Payroll management")
            };

            specializationService.GetAllSpecializationsAsync().Returns(specializations);

            // Act
            var result = await controller.GetAllSpecializations();

            // Assert
            await specializationService.Received(1).GetAllSpecializationsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<SpecializationResponse?>>(okResult.Value).ToList();
            Assert.Equal(specializations.Count, actual.Count);

            for (int i = 0; i < specializations.Count; i++)
            {
                AssertResponseMatches(specializations[i]!, actual[i]);
            }
        }

        [Fact]
        public async Task GetAllSpecializations_WhenNoSpecializationsExist_ReturnsOkWithEmptyList()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            specializationService.GetAllSpecializationsAsync().Returns(new List<SpecializationResponse?>());

            // Act
            var result = await controller.GetAllSpecializations();

            // Assert
            await specializationService.Received(1).GetAllSpecializationsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<SpecializationResponse?>>(okResult.Value);
            Assert.Empty(actual);
        }

        [Fact]
        public async Task GetAllSpecializations_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            specializationService.GetAllSpecializationsAsync().ThrowsAsync(new Exception("Service error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAllSpecializations());

            // Assert
            await specializationService.Received(1).GetAllSpecializationsAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetSpecializationById_WhenSpecializationExists_ReturnsOkWithSpecializationResponse()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var specialization = CreateSpecializationResponse(id: specializationId);

            specializationService.GetSpecializationByIdAsync(specializationId).Returns(specialization);

            // Act
            var result = await controller.GetSpecializationById(specializationId);

            // Assert
            await specializationService.Received(1).GetSpecializationByIdAsync(specializationId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<SpecializationResponse>(okResult.Value);
            Assert.Same(specialization, actual);
            AssertResponseMatches(specialization, actual);
        }

        [Fact]
        public async Task GetSpecializationById_WhenSpecializationDoesNotExist_ReturnsOkWithNull()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            specializationService.GetSpecializationByIdAsync(specializationId).Returns((SpecializationResponse?)null);

            // Act
            var result = await controller.GetSpecializationById(specializationId);

            // Assert
            await specializationService.Received(1).GetSpecializationByIdAsync(specializationId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task GetSpecializationById_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var expected = new Exception("service failure");
            specializationService.GetSpecializationByIdAsync(specializationId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetSpecializationById(specializationId));

            // Assert
            Assert.Same(expected, exception);
            await specializationService.Received(1).GetSpecializationByIdAsync(specializationId);
        }

        [Fact]
        public async Task CreateSpecialization_WithValidRequest_ReturnsCreatedWithSpecializationResponse()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var requestDto = new CreateSpecializationRequest { Name = "Tax Consulting", Description = "Tax related consulting services" };

            var createdSpecialization = CreateSpecializationResponse(id: 1, name: "Tax Consulting", description: "Tax related consulting services");

            specializationService.CreateSpecializationAsync(requestDto).Returns(createdSpecialization);

            // Act
            var result = await controller.CreateSpecialization(requestDto);

            // Assert
            await specializationService.Received(1).CreateSpecializationAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<SpecializationResponse>(createdResult.Value);
            Assert.Same(createdSpecialization, actual);
            AssertResponseMatches(createdSpecialization, actual);
        }

        [Fact]
        public async Task CreateSpecialization_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var requestDto = new CreateSpecializationRequest { Name = "Tax Consulting", Description = "Tax related consulting services" };

            var expected = new Exception("service failure");
            specializationService.CreateSpecializationAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateSpecialization(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await specializationService.Received(1).CreateSpecializationAsync(requestDto);
        }

        [Fact]
        public async Task UpdateSpecialization_WithValidRequest_ReturnsOkWithSpecializationResponse()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var requestDto = new UpdateSpecializationRequest { Name = "Payroll", Description = "Payroll management" };

            var updatedSpecialization = CreateSpecializationResponse(id: specializationId, name: "Payroll", description: "Payroll management");

            specializationService.UpdateSpecializationAsync(specializationId, requestDto).Returns(updatedSpecialization);

            // Act
            var result = await controller.UpdateSpecialization(specializationId, requestDto);

            // Assert
            await specializationService.Received(1).UpdateSpecializationAsync(specializationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<SpecializationResponse>(okResult.Value);
            Assert.Same(updatedSpecialization, actual);
            Assert.Equal(requestDto.Name, actual.Name);
            AssertResponseMatches(updatedSpecialization, actual);
        }

        [Fact]
        public async Task UpdateSpecialization_WithNameFieldUpdate_ReturnsUpdatedSpecializationResponse()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var requestDto = new UpdateSpecializationRequest { Name = "Payroll", Description = null };

            var updatedSpecialization = CreateSpecializationResponse(id: specializationId, name: "Payroll");

            specializationService.UpdateSpecializationAsync(specializationId, requestDto).Returns(updatedSpecialization);

            // Act
            var result = await controller.UpdateSpecialization(specializationId, requestDto);

            // Assert
            await specializationService.Received(1).UpdateSpecializationAsync(specializationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<SpecializationResponse>(okResult.Value);
            AssertResponseMatches(updatedSpecialization, actual);
        }

        [Fact]
        public async Task UpdateSpecialization_WithDescriptionFieldUpdate_ReturnsUpdatedSpecializationResponse()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var requestDto = new UpdateSpecializationRequest { Name = null, Description = "Payroll management" };

            var updatedSpecialization = CreateSpecializationResponse(id: specializationId, description: "Payroll management");

            specializationService.UpdateSpecializationAsync(specializationId, requestDto).Returns(updatedSpecialization);

            // Act
            var result = await controller.UpdateSpecialization(specializationId, requestDto);

            // Assert
            await specializationService.Received(1).UpdateSpecializationAsync(specializationId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<SpecializationResponse>(okResult.Value);
            AssertResponseMatches(updatedSpecialization, actual);
        }

        [Fact]
        public async Task UpdateSpecialization_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var requestDto = new UpdateSpecializationRequest { Name = "Payroll", Description = "Payroll management" };

            var expected = new Exception("service failure");
            specializationService.UpdateSpecializationAsync(specializationId, requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.UpdateSpecialization(specializationId, requestDto));

            // Assert
            await specializationService.Received(1).UpdateSpecializationAsync(specializationId, requestDto);

            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task SoftDeleteSpecialization_WithValidIdAndExistingSpecialization_ReturnsNoContent()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            specializationService.SoftDeleteSpecializationAsync(specializationId).Returns(true);

            // Act
            var result = await controller.SoftDeleteSpecialization(specializationId);

            // Assert
            await specializationService.Received(1).SoftDeleteSpecializationAsync(specializationId);

            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task SoftDeleteSpecialization_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new SpecializationController(specializationService);

            var expected = new Exception("service failure");
            specializationService.SoftDeleteSpecializationAsync(specializationId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.SoftDeleteSpecialization(specializationId));

            // Assert
            await specializationService.Received(1).SoftDeleteSpecializationAsync(specializationId);

            Assert.Same(expected, exception);
        }
    }
}
