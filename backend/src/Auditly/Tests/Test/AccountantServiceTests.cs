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
    public class AccountantServiceTests
    {
        private const string ValidRegistrationNumber = "123456";
        private const string OtherValidRegistrationNumber = "654321";

        private IAccountantRepository accountantRepository = Substitute.For<IAccountantRepository>();
        private IUserRepository userRepository = Substitute.For<IUserRepository>();

        private static Accountant CreateAccountant(
            int id = 1,
            int userId = 1,
            string companyName = "testcompany",
            string registrationNumber = ValidRegistrationNumber,
            int? specializationId = null)
        {
            return new Accountant
            {
                Id = id,
                UserId = userId,
                CompanyName = companyName,
                RegistrationNumber = registrationNumber,
                SpecializationId = specializationId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(Accountant expected, AccountantResponse? actual)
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
        public async Task GetAllAccountantsAsync_ReturnsListOfAccountantResponse()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var accountants = new List<Accountant>
            {
                CreateAccountant(1, 1, "company1", ValidRegistrationNumber, 1),
                CreateAccountant(2, 2, "company2", OtherValidRegistrationNumber, 2)
            };

            accountantRepository.GetAllAsync().Returns(accountants);

            // Act
            var result = await accountantService.GetAllAccountantsAsync();
            var actual = result.ToList();

            // Assert
            await accountantRepository.Received(1).GetAllAsync();

            Assert.IsAssignableFrom<IEnumerable<AccountantResponse?>>(result);
            Assert.Equal(accountants.Count, actual.Count);

            for (int i = 0; i < accountants.Count; i++)
                AssertResponseMatches(accountants[i], actual[i]);
        }

        [Fact]
        public async Task GetAllAccountantsAsync_WhenNoAccountantsExist_ReturnsEmptyList()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            accountantRepository.GetAllAsync().Returns(new List<Accountant>());

            // Act
            var result = await accountantService.GetAllAccountantsAsync();

            // Assert
            await accountantRepository.Received(1).GetAllAsync();
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<AccountantResponse>>(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAccountantsAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            accountantRepository.GetAllAsync().Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantService.GetAllAccountantsAsync());

            // Assert
            await accountantRepository.Received(1).GetAllAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetAccountantByIdAsync_WithValidId_ReturnsAccountantResponse()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var accountant = CreateAccountant(specializationId: 1);

            int accountantId = 1;

            accountantRepository.GetByIdAsync(accountantId).Returns(accountant);

            // Act
            var result = await accountantService.GetAccountantByIdAsync(accountantId);

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(accountantId);

            AssertResponseMatches(accountant, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetAccountantByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.GetAccountantByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await accountantRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetAccountantByIdAsync_WhenAccountantNotFound_ThrowsNotFound()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 99;

            accountantRepository.GetByIdAsync(id).Returns((Accountant?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.GetAccountantByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetAccountantByIdAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            accountantRepository.GetByIdAsync(1).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantService.GetAccountantByIdAsync(1));

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(1);

            Assert.Equal("Database error", exception.Message);
        }

        [Theory]
        [InlineData("123456")]
        [InlineData("  123456  ")]
        [InlineData("1")]
        [InlineData("0")]
        [InlineData("12345678901234")]
        public void IsValidRegistrationNumber_WithValidRegistrationNumber_ReturnsTrue(string registrationNumber)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            // Act
            var result = accountantService.IsValidRegistrationNumber(registrationNumber);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("123456789012345")]
        [InlineData("12345a")]
        [InlineData("abcdef")]
        [InlineData("123-456")]
        [InlineData("123 456")]
        [InlineData("-123456")]
        [InlineData("12.34")]
        public void IsValidRegistrationNumber_WithInvalidRegistrationNumber_ReturnsFalse(string? registrationNumber)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            // Act
            var result = accountantService.IsValidRegistrationNumber(registrationNumber!);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CreateAccountantAsync_WithValidRequest_ReturnsAccountantResponse()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber,
                SpecializationId = 1
            };

            var createdAccountant = CreateAccountant(1, requestDto.UserId, requestDto.CompanyName, requestDto.RegistrationNumber, requestDto.SpecializationId);

            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber).Returns((Accountant?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns(new User { Id = requestDto.UserId });
            accountantRepository.AddAsync(Arg.Any<Accountant>()).Returns(createdAccountant);

            // Act
            var result = await accountantService.CreateAccountantAsync(requestDto);

            // Assert
            await accountantRepository.Received(1).GetByRegistrationNumberAsync(requestDto.RegistrationNumber);

            await accountantRepository.Received(1).GetByCompanyNameAsync(requestDto.CompanyName);

            await userRepository.Received(1).GetByIdAsync(requestDto.UserId);

            await accountantRepository.Received(1).AddAsync(Arg.Any<Accountant>());

            AssertResponseMatches(createdAccountant, result);
        }

        [Fact]
        public async Task CreateAccountantAsync_WithoutSpecializationId_ReturnsAccountantResponseWithNullSpecializationId()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber,
                SpecializationId = null
            };

            var createdAccountant = CreateAccountant(1, requestDto.UserId, requestDto.CompanyName, requestDto.RegistrationNumber);

            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber).Returns((Accountant?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns(new User { Id = requestDto.UserId });
            accountantRepository.AddAsync(Arg.Any<Accountant>()).Returns(createdAccountant);

            // Act
            var result = await accountantService.CreateAccountantAsync(requestDto);

            // Assert
            await accountantRepository.Received(1).AddAsync(Arg.Is<Accountant>(a => a.SpecializationId == null));

            AssertResponseMatches(createdAccountant, result);
            Assert.Null(result.SpecializationId);
        }

        public static TheoryData<CreateAccountantRequest> InvalidCreateAccountantRequests = new TheoryData<CreateAccountantRequest>
        {
            new CreateAccountantRequest { UserId = 1, CompanyName = null!, RegistrationNumber = ValidRegistrationNumber },
            new CreateAccountantRequest { UserId = 1, CompanyName = "", RegistrationNumber = ValidRegistrationNumber },
            new CreateAccountantRequest { UserId = 1, CompanyName = " ", RegistrationNumber = ValidRegistrationNumber },
            new CreateAccountantRequest { UserId = 1, CompanyName = "testcompany", RegistrationNumber = null! },
            new CreateAccountantRequest { UserId = 1, CompanyName = "testcompany", RegistrationNumber = "" },
            new CreateAccountantRequest { UserId = 1, CompanyName = "testcompany", RegistrationNumber = "\t" },
            new CreateAccountantRequest { UserId = 1, CompanyName = "testcompany", RegistrationNumber = "12345a" },
            new CreateAccountantRequest { UserId = 1, CompanyName = "testcompany", RegistrationNumber = "123456789012345" },
            new CreateAccountantRequest { UserId = 1, CompanyName = "testcompany", RegistrationNumber = "invalid" },
            new CreateAccountantRequest { UserId = 0, CompanyName = "testcompany", RegistrationNumber = ValidRegistrationNumber },
            new CreateAccountantRequest { UserId = -1, CompanyName = "testcompany", RegistrationNumber = ValidRegistrationNumber }
        };

        [Theory]
        [MemberData(nameof(InvalidCreateAccountantRequests))]
        public async Task CreateAccountantAsync_WithInvalidFields_ThrowsInvalidArgument(CreateAccountantRequest requestDto)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.CreateAccountantAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().AddAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateAccountantAsync_WhenRegistrationNumberAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber
            };

            var existingAccountant = CreateAccountant(2, 2, "othercompany", requestDto.RegistrationNumber);

            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber)
                .Returns(existingAccountant);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.CreateAccountantAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRegistrationNumberAlreadyExists());

            // Assert
            await accountantRepository.Received(1).GetByRegistrationNumberAsync(requestDto.RegistrationNumber);

            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().AddAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateAccountantAsync_WhenCompanyNameAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber
            };

            var existingAccountant = CreateAccountant(2, 2, requestDto.CompanyName, OtherValidRegistrationNumber);

            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber).Returns((Accountant?)null);
            accountantRepository.GetByCompanyNameAsync(requestDto.CompanyName).Returns(existingAccountant);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.CreateAccountantAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowCompanyNameAlreadyExists());

            // Assert
            await accountantRepository.Received(1).GetByCompanyNameAsync(requestDto.CompanyName);

            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().AddAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateAccountantAsync_WhenUserNotFound_ThrowsNotFound()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 99,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber
            };

            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber).Returns((Accountant?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns((User?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.CreateAccountantAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await accountantRepository.Received(1).GetByRegistrationNumberAsync(requestDto.RegistrationNumber);

            await userRepository.Received(1).GetByIdAsync(requestDto.UserId);

            await accountantRepository.DidNotReceive().AddAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateAccountantAsync_WhenAddAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber
            };

            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber).Returns((Accountant?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns(new User { Id = requestDto.UserId });
            accountantRepository.AddAsync(Arg.Any<Accountant>()).Returns((Accountant?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.CreateAccountantAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await accountantRepository.Received(1).AddAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateAccountantAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new CreateAccountantRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                RegistrationNumber = ValidRegistrationNumber
            };

            accountantRepository.GetByRegistrationNumberAsync(Arg.Any<string>()).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantService.CreateAccountantAsync(requestDto));

            // Assert
            await accountantRepository.Received(1).GetByRegistrationNumberAsync(requestDto.RegistrationNumber);

            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().AddAsync(Arg.Any<Accountant>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WithValidIdAndRequest_ReturnsAccountantResponse()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var existing = CreateAccountant(id, 1, "oldcompany", ValidRegistrationNumber, 1);

            var requestDto = new UpdateAccountantRequest
            {
                CompanyName = "newcompany",
                RegistrationNumber = OtherValidRegistrationNumber
            };

            accountantRepository.GetByIdAsync(id).Returns(existing);
            accountantRepository.GetByRegistrationNumberAsync(requestDto.RegistrationNumber!).Returns((Accountant?)null);
            accountantRepository.UpdateAsync(Arg.Any<Accountant>()).Returns(callInfo => callInfo.Arg<Accountant>());

            // Act
            var result = await accountantService.UpdateAccountantAsync(id, requestDto);

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.Received(1).GetByRegistrationNumberAsync(requestDto.RegistrationNumber!);

            await accountantRepository.Received(1).UpdateAsync(Arg.Any<Accountant>());

            Assert.NotNull(result);
            Assert.IsType<AccountantResponse>(result);
            Assert.Equal(id, result.Id);
            Assert.Equal(requestDto.CompanyName, result.CompanyName);
            Assert.Equal(existing.SpecializationId, result.SpecializationId);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WithCompanyNameOnly_UpdatesOnlyCompanyName()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var existing = CreateAccountant(id, 1, "oldcompany", ValidRegistrationNumber);

            var requestDto = new UpdateAccountantRequest
            {
                CompanyName = "newcompany",
                RegistrationNumber = null
            };

            accountantRepository.GetByIdAsync(id).Returns(existing);
            accountantRepository.UpdateAsync(Arg.Any<Accountant>()).Returns(callInfo => callInfo.Arg<Accountant>());

            // Act
            var result = await accountantService.UpdateAccountantAsync(id, requestDto);

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.DidNotReceive().GetByRegistrationNumberAsync(Arg.Any<string>());

            await accountantRepository.Received(1).GetByCompanyNameAsync("newcompany");

            await accountantRepository.Received(1).UpdateAsync(Arg.Any<Accountant>());

            Assert.NotNull(result);
            Assert.Equal("newcompany", result.CompanyName);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WithRegistrationNumberOnly_UpdatesOnlyRegistrationNumber()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var existing = CreateAccountant(id, 1, "oldcompany", ValidRegistrationNumber);

            var requestDto = new UpdateAccountantRequest
            {
                CompanyName = null,
                RegistrationNumber = OtherValidRegistrationNumber
            };

            accountantRepository.GetByIdAsync(id).Returns(existing);
            accountantRepository.GetByRegistrationNumberAsync(OtherValidRegistrationNumber).Returns((Accountant?)null);
            accountantRepository.UpdateAsync(Arg.Any<Accountant>()).Returns(callInfo => callInfo.Arg<Accountant>());

            // Act
            var result = await accountantService.UpdateAccountantAsync(id, requestDto);

            // Assert
            await accountantRepository.Received(1).GetByRegistrationNumberAsync(OtherValidRegistrationNumber);

            await accountantRepository.Received(1).UpdateAsync(Arg.Is<Accountant>(a =>
                a.CompanyName == "oldcompany" && a.RegistrationNumber == OtherValidRegistrationNumber));

            Assert.NotNull(result);
            Assert.Equal("oldcompany", result.CompanyName);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WhenNoValuesProvided_ReturnsNull()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new UpdateAccountantRequest
            {
                CompanyName = null,
                RegistrationNumber = null
            };

            // Act
            var result = await accountantService.UpdateAccountantAsync(1, requestDto);

            // Assert
            await accountantRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task UpdateAccountantAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            var requestDto = new UpdateAccountantRequest { CompanyName = "newcompany" };

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.UpdateAccountantAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await accountantRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        public static TheoryData<UpdateAccountantRequest> InvalidUpdateAccountantRequests = new TheoryData<UpdateAccountantRequest>
        {
            new UpdateAccountantRequest { CompanyName = "", RegistrationNumber = null },
            new UpdateAccountantRequest { CompanyName = " ", RegistrationNumber = null },
            new UpdateAccountantRequest { CompanyName = null, RegistrationNumber = "" },
            new UpdateAccountantRequest { CompanyName = null, RegistrationNumber = "\n" },
            new UpdateAccountantRequest { CompanyName = "newcompany", RegistrationNumber = " " },
            new UpdateAccountantRequest { CompanyName = null, RegistrationNumber = "12345a" },
            new UpdateAccountantRequest { CompanyName = null, RegistrationNumber = "123456789012345" },
            new UpdateAccountantRequest { CompanyName = "newcompany", RegistrationNumber = "invalid" }
        };

        [Theory]
        [MemberData(nameof(InvalidUpdateAccountantRequests))]
        public async Task UpdateAccountantAsync_WithInvalidFields_ThrowsInvalidArgument(UpdateAccountantRequest requestDto)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.UpdateAccountantAsync(1, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await accountantRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WhenAccountantNotFound_ThrowsNotFound()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 99;
            var requestDto = new UpdateAccountantRequest { CompanyName = "newcompany" };

            accountantRepository.GetByIdAsync(id).Returns((Accountant?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.UpdateAccountantAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WhenNewRegistrationNumberAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var existing = CreateAccountant(id, 1, "oldcompany", ValidRegistrationNumber);
            var other = CreateAccountant(2, 2, "othercompany", OtherValidRegistrationNumber);

            var requestDto = new UpdateAccountantRequest { RegistrationNumber = OtherValidRegistrationNumber };

            accountantRepository.GetByIdAsync(id).Returns(existing);
            accountantRepository.GetByRegistrationNumberAsync(OtherValidRegistrationNumber).Returns(other);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.UpdateAccountantAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRegistrationNumberAlreadyExists());

            // Assert
            await accountantRepository.Received(1).GetByRegistrationNumberAsync(OtherValidRegistrationNumber);

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WhenNewCompanyNameAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var existing = CreateAccountant(id, 1, "oldcompany", ValidRegistrationNumber);
            var other = CreateAccountant(2, 2, "othercompany", OtherValidRegistrationNumber);

            var requestDto = new UpdateAccountantRequest { CompanyName = "othercompany" };

            accountantRepository.GetByIdAsync(id).Returns(existing);
            accountantRepository.GetByCompanyNameAsync("othercompany").Returns(other);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.UpdateAccountantAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowCompanyNameAlreadyExists());

            // Assert
            await accountantRepository.Received(1).GetByCompanyNameAsync("othercompany");

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WhenUpdateAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var existing = CreateAccountant(id);
            var requestDto = new UpdateAccountantRequest { CompanyName = "newcompany" };

            accountantRepository.GetByIdAsync(id).Returns(existing);
            accountantRepository.UpdateAsync(Arg.Any<Accountant>()).Returns((Accountant?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.UpdateAccountantAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await accountantRepository.Received(1).UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateAccountantAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;
            var requestDto = new UpdateAccountantRequest { CompanyName = "newcompany" };

            accountantRepository.GetByIdAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantService.UpdateAccountantAsync(id, requestDto));

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.DidNotReceive().UpdateAsync(Arg.Any<Accountant>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAccountantAsync_WithValidIdAndExistingAccountant_ReturnsTrue()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;

            accountantRepository.GetByIdAsync(id).Returns(CreateAccountant(id));
            accountantRepository.SoftDeleteAsync(id).Returns(true);

            // Act
            var result = await accountantService.SoftDeleteAccountantAsync(id);

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.Received(1).SoftDeleteAsync(id);

            Assert.True(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteAccountantAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.SoftDeleteAccountantAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await accountantRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await accountantRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAccountantAsync_WhenAccountantNotFound_ThrowsNotFound()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 99;

            accountantRepository.GetByIdAsync(id).Returns((Accountant?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.SoftDeleteAccountantAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAccountantAsync_WhenAccountantIsAlreadyDeleted_ThrowsRecordAlreadyDeleted()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;

            var accountant = CreateAccountant(id);
            accountant.IsDeleted = true;

            accountantRepository.GetByIdAsync(id).Returns(accountant);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => accountantService.SoftDeleteAccountantAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteAccountantAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var accountantService = new AccountantService(accountantRepository, userRepository);

            int id = 1;

            accountantRepository.GetByIdAsync(id).Returns(CreateAccountant(id));
            accountantRepository.SoftDeleteAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => accountantService.SoftDeleteAccountantAsync(id));

            // Assert
            await accountantRepository.Received(1).GetByIdAsync(id);

            await accountantRepository.Received(1).SoftDeleteAsync(id);

            Assert.Equal("Database error", exception.Message);
        }
    }
}
