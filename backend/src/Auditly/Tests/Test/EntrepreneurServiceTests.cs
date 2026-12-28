using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Application.Services;
using Domain.Interface;
using Domain.Model;
using Infrastructure.Repository;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class EntrepreneurServiceTests
    {
        private const string ValidTaxNumber = "12345676-2-41";
        private const string OtherValidTaxNumber = "17700001-5-41";

        private IEntrepreneurRepository entrepreneurRepository = Substitute.For<IEntrepreneurRepository>();
        private IUserRepository userRepository = Substitute.For<IUserRepository>();

        private static Entrepreneur CreateEntrepreneur(int id = 1, int userId = 1, string companyName = "testcompany", string taxNumber = ValidTaxNumber, int? locationId = null)
        {
            return new Entrepreneur
            {
                Id = id,
                UserId = userId,
                CompanyName = companyName,
                TaxNumber = taxNumber,
                LocationId = locationId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(Entrepreneur expected, EntrepreneurResponse? actual)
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
        public async Task GetAllEntrepreneursAsync_ReturnsListOfEntrepreneurResponse()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var entrepreneurs = new List<Entrepreneur>
            {
                CreateEntrepreneur(1, 1, "company1", ValidTaxNumber, 1),
                CreateEntrepreneur(2, 2, "company2", OtherValidTaxNumber, 2)
            };

            entrepreneurRepository.GetAllAsync().Returns(entrepreneurs);

            // Act
            var result = await entrepreneurService.GetAllEntrepreneursAsync();
            var actual = result.ToList();

            // Assert
            await entrepreneurRepository.Received(1).GetAllAsync();

            Assert.IsAssignableFrom<IEnumerable<EntrepreneurResponse?>>(result);
            Assert.Equal(entrepreneurs.Count, actual.Count);

            for (int i = 0; i < entrepreneurs.Count; i++)
                AssertResponseMatches(entrepreneurs[i], actual[i]);
        }

        [Fact]
        public async Task GetAllEntrepreneursAsync_WhenNoEntrepreneursExist_ReturnsEmptyList()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            entrepreneurRepository.GetAllAsync().Returns(new List<Entrepreneur>());

            // Act
            var result = await entrepreneurService.GetAllEntrepreneursAsync();

            // Assert
            await entrepreneurRepository.Received(1).GetAllAsync();
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<EntrepreneurResponse>>(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllEntrepreneursAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            entrepreneurRepository.GetAllAsync().Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurService.GetAllEntrepreneursAsync());

            // Assert
            await entrepreneurRepository.Received(1).GetAllAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetEntrepreneurByIdAsync_WithValidId_ReturnsEntrepreneurResponse()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var entrepreneur = CreateEntrepreneur(locationId: 1);

            int entrepreneurId = 1;

            entrepreneurRepository.GetByIdAsync(entrepreneurId).Returns(entrepreneur);

            // Act
            var result = await entrepreneurService.GetEntrepreneurByIdAsync(entrepreneurId);

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(entrepreneurId);

            AssertResponseMatches(entrepreneur, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetEntrepreneurByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.GetEntrepreneurByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await entrepreneurRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetEntrepreneurByIdAsync_WhenEntrepreneurNotFound_ThrowsNotFound()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 99;

            entrepreneurRepository.GetByIdAsync(id).Returns((Entrepreneur?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.GetEntrepreneurByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetEntrepreneurByIdAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            entrepreneurRepository.GetByIdAsync(1).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurService.GetEntrepreneurByIdAsync(1));

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(1);

            Assert.Equal("Database error", exception.Message);
        }

        [Theory]
        [InlineData("12345676-2-41")]
        [InlineData("  12345676-2-41  ")]
        [InlineData("17700001-5-41")]
        [InlineData("12345676-1-01")]
        [InlineData("12345676-9-51")]
        public void IsValidTaxNumber_WithValidTaxNumber_ReturnsTrue(string taxNumber)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            // Act
            var result = entrepreneurService.IsValidTaxNumber(taxNumber);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("12345676241")]
        [InlineData("12345676-2-411")]
        [InlineData("12345676_2_41")]
        [InlineData("1234567a-2-41")]
        [InlineData("12345678-2-41")]
        [InlineData("12345676-6-41")]
        [InlineData("12345676-0-41")]
        [InlineData("12345676-a-41")]
        [InlineData("12345676-5-41")]
        [InlineData("12345676-2-4a")]
        [InlineData("12345676-2-00")]
        [InlineData("12345676-2-45")]
        [InlineData("12345676-2-99")]
        public void IsValidTaxNumber_WithInvalidTaxNumber_ReturnsFalse(string? taxNumber)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            // Act
            var result = entrepreneurService.IsValidTaxNumber(taxNumber!);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WithValidRequest_ReturnsEntrepreneurResponse()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber,
                LocationId = 1
            };

            var createdEntrepreneur = CreateEntrepreneur(1, requestDto.UserId, requestDto.CompanyName, requestDto.TaxNumber, requestDto.LocationId);

            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber).Returns((Entrepreneur?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns(new User { Id = requestDto.UserId });
            entrepreneurRepository.AddAsync(Arg.Any<Entrepreneur>()).Returns(createdEntrepreneur);

            // Act
            var result = await entrepreneurService.CreateEntrepreneurAsync(requestDto);

            // Assert
            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(requestDto.TaxNumber);

            await entrepreneurRepository.Received(1).GetByCompanyNameAsync(requestDto.CompanyName);

            await userRepository.Received(1).GetByIdAsync(requestDto.UserId);

            await entrepreneurRepository.Received(1).AddAsync(Arg.Any<Entrepreneur>());

            AssertResponseMatches(createdEntrepreneur, result);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WithoutLocationId_ReturnsEntrepreneurResponseWithNullLocationId()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber,
                LocationId = null
            };

            var createdEntrepreneur = CreateEntrepreneur(1, requestDto.UserId, requestDto.CompanyName, requestDto.TaxNumber);

            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber).Returns((Entrepreneur?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns(new User { Id = requestDto.UserId });
            entrepreneurRepository.AddAsync(Arg.Any<Entrepreneur>()).Returns(createdEntrepreneur);

            // Act
            var result = await entrepreneurService.CreateEntrepreneurAsync(requestDto);

            // Assert
            await entrepreneurRepository.Received(1).AddAsync(Arg.Is<Entrepreneur>(e => e.LocationId == null));

            AssertResponseMatches(createdEntrepreneur, result);
            Assert.Null(result.LocationId);
        }

        public static TheoryData<CreateEntrepreneurRequest> InvalidCreateEntrepreneurRequests = new TheoryData<CreateEntrepreneurRequest>
        {
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = null!, TaxNumber = ValidTaxNumber },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = "", TaxNumber = ValidTaxNumber },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = " ", TaxNumber = ValidTaxNumber },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = "testcompany", TaxNumber = null! },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = "testcompany", TaxNumber = "" },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = "testcompany", TaxNumber = "\t" },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = "testcompany", TaxNumber = "12345678-2-41" },
            new CreateEntrepreneurRequest { UserId = 1, CompanyName = "testcompany", TaxNumber = "invalid" },
            new CreateEntrepreneurRequest { UserId = 0, CompanyName = "testcompany", TaxNumber = ValidTaxNumber },
            new CreateEntrepreneurRequest { UserId = -1, CompanyName = "testcompany", TaxNumber = ValidTaxNumber }
        };

        [Theory]
        [MemberData(nameof(InvalidCreateEntrepreneurRequests))]
        public async Task CreateEntrepreneurAsync_WithInvalidFields_ThrowsInvalidArgument(CreateEntrepreneurRequest requestDto)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.CreateEntrepreneurAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().AddAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WhenTaxNumberAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber
            };

            var existingEntrepreneur = CreateEntrepreneur(2, 2, "othercompany", requestDto.TaxNumber);

            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber)
                .Returns(existingEntrepreneur);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.CreateEntrepreneurAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowTaxNumberAlreadyExists());

            // Assert
            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(requestDto.TaxNumber);

            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().AddAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WhenCompanyNameAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber
            };

            var existingEntrepreneur = CreateEntrepreneur(2, 2, requestDto.CompanyName, OtherValidTaxNumber);

            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber).Returns((Entrepreneur?)null);
            entrepreneurRepository.GetByCompanyNameAsync(requestDto.CompanyName).Returns(existingEntrepreneur);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.CreateEntrepreneurAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowCompanyNameAlreadyExists());

            // Assert
            await entrepreneurRepository.Received(1).GetByCompanyNameAsync(requestDto.CompanyName);

            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().AddAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WhenUserNotFound_ThrowsNotFound()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 99,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber
            };

            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber).Returns((Entrepreneur?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns((User?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.CreateEntrepreneurAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(requestDto.TaxNumber);

            await userRepository.Received(1).GetByIdAsync(requestDto.UserId);

            await entrepreneurRepository.DidNotReceive().AddAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WhenAddAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber
            };

            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber).Returns((Entrepreneur?)null);
            userRepository.GetByIdAsync(requestDto.UserId).Returns(new User { Id = requestDto.UserId });
            entrepreneurRepository.AddAsync(Arg.Any<Entrepreneur>()).Returns((Entrepreneur?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.CreateEntrepreneurAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await entrepreneurRepository.Received(1).AddAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateEntrepreneurAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new CreateEntrepreneurRequest
            {
                UserId = 1,
                CompanyName = "testcompany",
                TaxNumber = ValidTaxNumber
            };

            entrepreneurRepository.GetByTaxNumberAsync(Arg.Any<string>()).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurService.CreateEntrepreneurAsync(requestDto));

            // Assert
            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(requestDto.TaxNumber);

            await userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().AddAsync(Arg.Any<Entrepreneur>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WithValidIdAndRequest_ReturnsEntrepreneurResponse()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var existing = CreateEntrepreneur(id, 1, "oldcompany", ValidTaxNumber, 1);

            var requestDto = new UpdateEntrepreneurRequest
            {
                CompanyName = "newcompany",
                TaxNumber = OtherValidTaxNumber
            };

            entrepreneurRepository.GetByIdAsync(id).Returns(existing);
            entrepreneurRepository.GetByTaxNumberAsync(requestDto.TaxNumber!).Returns((Entrepreneur?)null);
            entrepreneurRepository.UpdateAsync(Arg.Any<Entrepreneur>()).Returns(callInfo => callInfo.Arg<Entrepreneur>());

            // Act
            var result = await entrepreneurService.UpdateEntrepreneurAsync(id, requestDto);

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(requestDto.TaxNumber!);

            await entrepreneurRepository.Received(1).UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.NotNull(result);
            Assert.IsType<EntrepreneurResponse>(result);
            Assert.Equal(id, result.Id);
            Assert.Equal(requestDto.CompanyName, result.CompanyName);
            Assert.Equal(existing.LocationId, result.LocationId);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WithCompanyNameOnly_UpdatesOnlyCompanyName()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var existing = CreateEntrepreneur(id, 1, "oldcompany", ValidTaxNumber);

            var requestDto = new UpdateEntrepreneurRequest
            {
                CompanyName = "newcompany",
                TaxNumber = null
            };

            entrepreneurRepository.GetByIdAsync(id).Returns(existing);
            entrepreneurRepository.UpdateAsync(Arg.Any<Entrepreneur>()).Returns(callInfo => callInfo.Arg<Entrepreneur>());

            // Act
            var result = await entrepreneurService.UpdateEntrepreneurAsync(id, requestDto);

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.DidNotReceive().GetByTaxNumberAsync(Arg.Any<string>());

            await entrepreneurRepository.Received(1).GetByCompanyNameAsync("newcompany");

            await entrepreneurRepository.Received(1).UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.NotNull(result);
            Assert.Equal("newcompany", result.CompanyName);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WithTaxNumberOnly_UpdatesOnlyTaxNumber()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var existing = CreateEntrepreneur(id, 1, "oldcompany", ValidTaxNumber);

            var requestDto = new UpdateEntrepreneurRequest
            {
                CompanyName = null,
                TaxNumber = OtherValidTaxNumber
            };

            entrepreneurRepository.GetByIdAsync(id).Returns(existing);
            entrepreneurRepository.GetByTaxNumberAsync(OtherValidTaxNumber).Returns((Entrepreneur?)null);
            entrepreneurRepository.UpdateAsync(Arg.Any<Entrepreneur>()).Returns(callInfo => callInfo.Arg<Entrepreneur>());

            // Act
            var result = await entrepreneurService.UpdateEntrepreneurAsync(id, requestDto);

            // Assert
            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(OtherValidTaxNumber);

            await entrepreneurRepository.Received(1).UpdateAsync(Arg.Is<Entrepreneur>(e =>
                e.CompanyName == "oldcompany" && e.TaxNumber == OtherValidTaxNumber));

            Assert.NotNull(result);
            Assert.Equal("oldcompany", result.CompanyName);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WhenNoValuesProvided_ReturnsNull()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new UpdateEntrepreneurRequest
            {
                CompanyName = null,
                TaxNumber = null
            };

            // Act
            var result = await entrepreneurService.UpdateEntrepreneurAsync(1, requestDto);

            // Assert
            await entrepreneurRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task UpdateEntrepreneurAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "newcompany" };

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.UpdateEntrepreneurAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await entrepreneurRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        public static TheoryData<UpdateEntrepreneurRequest> InvalidUpdateEntrepreneurRequests = new TheoryData<UpdateEntrepreneurRequest>
        {
            new UpdateEntrepreneurRequest { CompanyName = "", TaxNumber = null },
            new UpdateEntrepreneurRequest { CompanyName = " ", TaxNumber = null },
            new UpdateEntrepreneurRequest { CompanyName = null, TaxNumber = "" },
            new UpdateEntrepreneurRequest { CompanyName = null, TaxNumber = "\n" },
            new UpdateEntrepreneurRequest { CompanyName = "newcompany", TaxNumber = " " },
            new UpdateEntrepreneurRequest { CompanyName = null, TaxNumber = "12345678-2-41" },
            new UpdateEntrepreneurRequest { CompanyName = "newcompany", TaxNumber = "invalid" }
        };

        [Theory]
        [MemberData(nameof(InvalidUpdateEntrepreneurRequests))]
        public async Task UpdateEntrepreneurAsync_WithInvalidFields_ThrowsInvalidArgument(UpdateEntrepreneurRequest requestDto)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.UpdateEntrepreneurAsync(1, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await entrepreneurRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WhenEntrepreneurNotFound_ThrowsNotFound()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 99;
            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "newcompany" };

            entrepreneurRepository.GetByIdAsync(id).Returns((Entrepreneur?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.UpdateEntrepreneurAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WhenNewTaxNumberAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var existing = CreateEntrepreneur(id, 1, "oldcompany", ValidTaxNumber);
            var other = CreateEntrepreneur(2, 2, "othercompany", OtherValidTaxNumber);

            var requestDto = new UpdateEntrepreneurRequest { TaxNumber = OtherValidTaxNumber };

            entrepreneurRepository.GetByIdAsync(id).Returns(existing);
            entrepreneurRepository.GetByTaxNumberAsync(OtherValidTaxNumber).Returns(other);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.UpdateEntrepreneurAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowTaxNumberAlreadyExists());

            // Assert
            await entrepreneurRepository.Received(1).GetByTaxNumberAsync(OtherValidTaxNumber);

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WhenNewCompanyNameAlreadyExists_ThrowsConflict()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var existing = CreateEntrepreneur(id, 1, "oldcompany", ValidTaxNumber);
            var other = CreateEntrepreneur(2, 2, "othercompany", OtherValidTaxNumber);

            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "othercompany" };

            entrepreneurRepository.GetByIdAsync(id).Returns(existing);
            entrepreneurRepository.GetByCompanyNameAsync("othercompany").Returns(other);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.UpdateEntrepreneurAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowCompanyNameAlreadyExists());

            // Assert
            await entrepreneurRepository.Received(1).GetByCompanyNameAsync("othercompany");

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WhenUpdateAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var existing = CreateEntrepreneur(id);
            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "newcompany" };

            entrepreneurRepository.GetByIdAsync(id).Returns(existing);
            entrepreneurRepository.UpdateAsync(Arg.Any<Entrepreneur>()).Returns((Entrepreneur?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.UpdateEntrepreneurAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await entrepreneurRepository.Received(1).UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateEntrepreneurAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;
            var requestDto = new UpdateEntrepreneurRequest { CompanyName = "newcompany" };

            entrepreneurRepository.GetByIdAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurService.UpdateEntrepreneurAsync(id, requestDto));

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.DidNotReceive().UpdateAsync(Arg.Any<Entrepreneur>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteEntrepreneurAsync_WithValidIdAndExistingEntrepreneur_ReturnsTrue()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;

            entrepreneurRepository.GetByIdAsync(id).Returns(CreateEntrepreneur(id));
            entrepreneurRepository.SoftDeleteAsync(id).Returns(true);

            // Act
            var result = await entrepreneurService.SoftDeleteEntrepreneurAsync(id);

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.Received(1).SoftDeleteAsync(id);

            Assert.True(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteEntrepreneurAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.SoftDeleteEntrepreneurAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await entrepreneurRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await entrepreneurRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteEntrepreneurAsync_WhenEntrepreneurNotFound_ThrowsNotFound()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 99;

            entrepreneurRepository.GetByIdAsync(id).Returns((Entrepreneur?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.SoftDeleteEntrepreneurAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteEntrepreneurAsync_WhenEntrepreneurIsAlreadyDeleted_ThrowsRecordAlreadyDeleted()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;

            var entrepreneur = CreateEntrepreneur(id);
            entrepreneur.IsDeleted = true;

            entrepreneurRepository.GetByIdAsync(id).Returns(entrepreneur);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => entrepreneurService.SoftDeleteEntrepreneurAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteEntrepreneurAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var entrepreneurService = new EntrepreneurService(entrepreneurRepository, userRepository);

            int id = 1;

            entrepreneurRepository.GetByIdAsync(id).Returns(CreateEntrepreneur(id));
            entrepreneurRepository.SoftDeleteAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => entrepreneurService.SoftDeleteEntrepreneurAsync(id));

            // Assert
            await entrepreneurRepository.Received(1).GetByIdAsync(id);

            await entrepreneurRepository.Received(1).SoftDeleteAsync(id);

            Assert.Equal("Database error", exception.Message);
        }
    }
}
