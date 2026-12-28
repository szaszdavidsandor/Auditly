using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using WebApi.Controllers;

namespace Tests.Test
{
    public class AccountantControllerTests
    {
        private IAccountantService accountantService = Substitute.For<IAccountantService>();

        private int accountantId = 1;

        private static AccountantResponse CreateAccountantResponse(int id = 1, int userId = 1, string companyName = "testcompany", int? specializationId = null, DateTime? createdAt = null, DateTime? updatedAt = null)
        {
            return new AccountantResponse
            {
                Id = id,
                UserId = userId,
                CompanyName = companyName,
                SpecializationId = specializationId,
                CreatedAt = createdAt ?? DateTime.UtcNow,
                UpdatedAt = updatedAt ?? DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(AccountantResponse expected, AccountantResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<AccountantResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.UserId, actual.UserId);
            Assert.Equal(expected.CompanyName, actual.CompanyName);
            Assert.Equal(expected.SpecializationId, actual.SpecializationId);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
            Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
        }

        [Fact]
        public async Task GetAllAccountants_WhenAccountantsExist_ReturnsOkWithAccountantResponses()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var accountants = new List<AccountantResponse?>
            {
                CreateAccountantResponse(id: 1, userId: 10, companyName: "Company One", specializationId: 1),
                CreateAccountantResponse(id: 2, userId: 20, companyName: "Company Two")
            };

            accountantService.GetAllAccountantsAsync().Returns(accountants);

            // Act
            var result = await controller.GetAllAccountants();

            // Assert
            await accountantService.Received(1).GetAllAccountantsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<AccountantResponse?>>(okResult.Value).ToList();
            Assert.Equal(accountants.Count, actual.Count);

            for (int i = 0; i < accountants.Count; i++)
            {
                AssertResponseMatches(accountants[i]!, actual[i]);
            }
        }

        [Fact]
        public async Task GetAllAccountants_WhenNoAccountantsExist_ReturnsOkWithEmptyList()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            accountantService.GetAllAccountantsAsync().Returns(new List<AccountantResponse?>());

            // Act
            var result = await controller.GetAllAccountants();

            // Assert
            await accountantService.Received(1).GetAllAccountantsAsync();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsAssignableFrom<IEnumerable<AccountantResponse?>>(okResult.Value);
            Assert.Empty(actual);
        }

        [Fact]
        public async Task GetAllAccountants_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            accountantService.GetAllAccountantsAsync().ThrowsAsync(new Exception("Service error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAllAccountants());

            // Assert
            await accountantService.Received(1).GetAllAccountantsAsync();

            Assert.Equal("Service error", exception.Message);
        }

        [Fact]
        public async Task GetAccountantById_WhenAccountantExists_ReturnsOkWithAccountantResponse()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var accountant = CreateAccountantResponse(id: accountantId, userId: 10, companyName: "Company One", specializationId: 1);

            accountantService.GetAccountantByIdAsync(accountantId).Returns(accountant);

            // Act
            var result = await controller.GetAccountantById(accountantId);

            // Assert
            await accountantService.Received(1).GetAccountantByIdAsync(accountantId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<AccountantResponse>(okResult.Value);
            Assert.Same(accountant, actual);
            AssertResponseMatches(accountant, actual);
        }

        [Fact]
        public async Task GetAccountantById_WhenAccountantDoesNotExist_ReturnsOkWithNull()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            accountantService.GetAccountantByIdAsync(accountantId).Returns((AccountantResponse?)null);

            // Act
            var result = await controller.GetAccountantById(accountantId);

            // Assert
            await accountantService.Received(1).GetAccountantByIdAsync(accountantId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Null(okResult.Value);
        }

        [Fact]
        public async Task GetAccountantById_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var expected = new Exception("service failure");
            accountantService.GetAccountantByIdAsync(accountantId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.GetAccountantById(accountantId));

            // Assert
            Assert.Same(expected, exception);
            await accountantService.Received(1).GetAccountantByIdAsync(accountantId);
        }

        [Fact]
        public async Task CreateAccountant_WithValidRequest_ReturnsCreatedWithAccountantResponse()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new CreateAccountantRequest { UserId = 10, CompanyName = "Company One", RegistrationNumber = "123456", SpecializationId = 1 };

            var createdAccountant = CreateAccountantResponse(id: 1, userId: 10, companyName: "Company One", specializationId: requestDto.SpecializationId);

            accountantService.CreateAccountantAsync(requestDto).Returns(createdAccountant);

            // Act
            var result = await controller.CreateAccountant(requestDto);

            // Assert
            await accountantService.Received(1).CreateAccountantAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<AccountantResponse>(createdResult.Value);
            Assert.Same(createdAccountant, actual);
            AssertResponseMatches(createdAccountant, actual);
            Assert.Equal(requestDto.SpecializationId, actual.SpecializationId);
        }

        [Fact]
        public async Task CreateAccountant_WithoutSpecializationId_ReturnsCreatedWithAccountantResponseWithNullSpecializationId()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new CreateAccountantRequest { UserId = 10, CompanyName = "Company One", RegistrationNumber = "123456", SpecializationId = null };

            var createdAccountant = CreateAccountantResponse(id: 1, userId: 10, companyName: "Company One", specializationId: null);

            accountantService.CreateAccountantAsync(requestDto).Returns(createdAccountant);

            // Act
            var result = await controller.CreateAccountant(requestDto);

            // Assert
            await accountantService.Received(1).CreateAccountantAsync(requestDto);

            var createdResult = Assert.IsAssignableFrom<ObjectResult>(result.Result);
            Assert.Equal(201, createdResult.StatusCode);

            var actual = Assert.IsType<AccountantResponse>(createdResult.Value);
            Assert.Same(createdAccountant, actual);
            AssertResponseMatches(createdAccountant, actual);
            Assert.Null(actual.SpecializationId);
        }

        [Fact]
        public async Task CreateAccountant_WhenServiceThrows_PropagatesException()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new CreateAccountantRequest { UserId = 10, CompanyName = "Company One", RegistrationNumber = "123456" };

            var expected = new Exception("service failure");
            accountantService.CreateAccountantAsync(requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.CreateAccountant(requestDto));

            // Assert
            Assert.Same(expected, exception);
            await accountantService.Received(1).CreateAccountantAsync(requestDto);
        }

        [Fact]
        public async Task UpdateAccountant_WithValidRequest_ReturnsOkWithAccountantResponse()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new UpdateAccountantRequest { CompanyName = "New Company", RegistrationNumber = "654321" };

            var updatedAccountant = CreateAccountantResponse(id: accountantId, userId: 10, companyName: "New Company", specializationId: 1);

            accountantService.UpdateAccountantAsync(accountantId, requestDto).Returns(updatedAccountant);

            // Act
            var result = await controller.UpdateAccountant(accountantId, requestDto);

            // Assert
            await accountantService.Received(1).UpdateAccountantAsync(accountantId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<AccountantResponse>(okResult.Value);
            Assert.Same(updatedAccountant, actual);
            Assert.Equal(requestDto.CompanyName, actual.CompanyName);
            AssertResponseMatches(updatedAccountant, actual);
        }

        [Fact]
        public async Task UpdateAccountant_WithCompanyNameFieldUpdate_ReturnsUpdatedAccountantResponse()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new UpdateAccountantRequest { CompanyName = "New Company", RegistrationNumber = null };

            var updatedAccountant = CreateAccountantResponse(id: accountantId, userId: 10, companyName: "New Company");

            accountantService.UpdateAccountantAsync(accountantId, requestDto).Returns(updatedAccountant);

            // Act
            var result = await controller.UpdateAccountant(accountantId, requestDto);

            // Assert
            await accountantService.Received(1).UpdateAccountantAsync(accountantId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<AccountantResponse>(okResult.Value);
            AssertResponseMatches(updatedAccountant, actual);
        }

        [Fact]
        public async Task UpdateAccountant_WithRegistrationNumberFieldUpdate_ReturnsUpdatedAccountantResponse()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new UpdateAccountantRequest { CompanyName = null, RegistrationNumber = "654321" };

            var updatedAccountant = CreateAccountantResponse(id: accountantId, userId: 10, companyName: "Old Company");

            accountantService.UpdateAccountantAsync(accountantId, requestDto).Returns(updatedAccountant);

            // Act
            var result = await controller.UpdateAccountant(accountantId, requestDto);

            // Assert
            await accountantService.Received(1).UpdateAccountantAsync(accountantId, requestDto);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

            var actual = Assert.IsType<AccountantResponse>(okResult.Value);
            AssertResponseMatches(updatedAccountant, actual);
        }

        [Fact]
        public async Task UpdateAccountant_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var requestDto = new UpdateAccountantRequest { CompanyName = "New Company", RegistrationNumber = "654321" };

            var expected = new Exception("service failure");
            accountantService.UpdateAccountantAsync(accountantId, requestDto).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.UpdateAccountant(accountantId, requestDto));

            // Assert
            await accountantService.Received(1).UpdateAccountantAsync(accountantId, requestDto);

            Assert.Same(expected, exception);
        }

        [Fact]
        public async Task SoftDeleteAccountant_WithValidIdAndExistingAccountant_ReturnsNoContent()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            accountantService.SoftDeleteAccountantAsync(accountantId).Returns(true);

            // Act
            var result = await controller.SoftDeleteAccountant(accountantId);

            // Assert
            await accountantService.Received(1).SoftDeleteAccountantAsync(accountantId);

            var noContentResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task SoftDeleteAccountant_WhenServiceThrowsException_PropagatesException()
        {
            // Arrange
            var controller = new AccountantController(accountantService);

            var expected = new Exception("service failure");
            accountantService.SoftDeleteAccountantAsync(accountantId).ThrowsAsync(expected);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.SoftDeleteAccountant(accountantId));

            // Assert
            await accountantService.Received(1).SoftDeleteAccountantAsync(accountantId);

            Assert.Same(expected, exception);
        }
    }
}
