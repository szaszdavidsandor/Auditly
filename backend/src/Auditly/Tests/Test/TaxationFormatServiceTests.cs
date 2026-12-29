using Application.DTO.Request;
using Application.DTO.Response;
using Application.Exceptions;
using Application.Service;
using Domain.Interface;
using Domain.Model;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Tests.Test
{
    public class TaxationFormatServiceTests
    {
        private ITaxationFormatRepository taxationFormatRepository = Substitute.For<ITaxationFormatRepository>();

        private static TaxationFormat CreateTaxationFormat(int id = 1, string name = "Flat-rate tax", string? description = "Flat-rate taxation")
        {
            return new TaxationFormat
            {
                Id = id,
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(TaxationFormat expected, TaxationFormatResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<TaxationFormatResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllTaxationFormatsAsync_ReturnsListOfTaxationFormatResponse()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var taxationFormats = new List<TaxationFormat>
            {
                CreateTaxationFormat(1, "Flat-rate tax", "Flat-rate taxation"),
                CreateTaxationFormat(2, "KATA", "Fixed-rate tax for small taxpayers")
            };

            taxationFormatRepository.GetAllAsync().Returns(taxationFormats);

            // Act
            var result = await taxationFormatService.GetAllTaxationFormatsAsync();
            var actual = result.ToList();

            // Assert
            await taxationFormatRepository.Received(1).GetAllAsync();

            Assert.IsAssignableFrom<IEnumerable<TaxationFormatResponse?>>(result);
            Assert.Equal(taxationFormats.Count, actual.Count);

            for (int i = 0; i < taxationFormats.Count; i++)
                AssertResponseMatches(taxationFormats[i], actual[i]);
        }

        [Fact]
        public async Task GetAllTaxationFormatsAsync_WhenNoTaxationFormatsExist_ReturnsEmptyList()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            taxationFormatRepository.GetAllAsync().Returns(new List<TaxationFormat>());

            // Act
            var result = await taxationFormatService.GetAllTaxationFormatsAsync();

            // Assert
            await taxationFormatRepository.Received(1).GetAllAsync();
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<TaxationFormatResponse>>(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllTaxationFormatsAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            taxationFormatRepository.GetAllAsync().Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatService.GetAllTaxationFormatsAsync());

            // Assert
            await taxationFormatRepository.Received(1).GetAllAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetTaxationFormatByIdAsync_WithValidId_ReturnsTaxationFormatResponse()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var taxationFormat = CreateTaxationFormat();

            int taxationFormatId = 1;

            taxationFormatRepository.GetByIdAsync(taxationFormatId).Returns(taxationFormat);

            // Act
            var result = await taxationFormatService.GetTaxationFormatByIdAsync(taxationFormatId);

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(taxationFormatId);

            AssertResponseMatches(taxationFormat, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetTaxationFormatByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.GetTaxationFormatByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetTaxationFormatByIdAsync_WhenTaxationFormatNotFound_ThrowsNotFound()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 99;

            taxationFormatRepository.GetByIdAsync(id).Returns((TaxationFormat?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.GetTaxationFormatByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetTaxationFormatByIdAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            taxationFormatRepository.GetByIdAsync(1).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatService.GetTaxationFormatByIdAsync(1));

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(1);

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task CreateTaxationFormatAsync_WithValidRequest_ReturnsTaxationFormatResponse()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var requestDto = new CreateTaxationFormatRequest
            {
                Name = "Flat-rate tax",
                Description = "Flat-rate taxation"
            };

            var createdTaxationFormat = CreateTaxationFormat(1, requestDto.Name, requestDto.Description);

            taxationFormatRepository.GetByNameAsync(requestDto.Name).Returns((TaxationFormat?)null);
            taxationFormatRepository.AddAsync(Arg.Any<TaxationFormat>()).Returns(createdTaxationFormat);

            // Act
            var result = await taxationFormatService.CreateTaxationFormatAsync(requestDto);

            // Assert
            await taxationFormatRepository.Received(1).GetByNameAsync(requestDto.Name);

            await taxationFormatRepository.Received(1).AddAsync(Arg.Any<TaxationFormat>());

            AssertResponseMatches(createdTaxationFormat, result);
        }

        public static TheoryData<CreateTaxationFormatRequest?> InvalidCreateTaxationFormatRequests = new TheoryData<CreateTaxationFormatRequest?>
        {
            null,
            new CreateTaxationFormatRequest { Name = null!, Description = "Flat-rate taxation" },
            new CreateTaxationFormatRequest { Name = "", Description = "Flat-rate taxation" },
            new CreateTaxationFormatRequest { Name = " ", Description = "Flat-rate taxation" },
            new CreateTaxationFormatRequest { Name = "Flat-rate tax", Description = null },
            new CreateTaxationFormatRequest { Name = "Flat-rate tax", Description = "" },
            new CreateTaxationFormatRequest { Name = "Flat-rate tax", Description = "\t" }
        };

        [Theory]
        [MemberData(nameof(InvalidCreateTaxationFormatRequests))]
        public async Task CreateTaxationFormatAsync_WithInvalidFields_ThrowsInvalidArgument(CreateTaxationFormatRequest? requestDto)
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.CreateTaxationFormatAsync(requestDto!));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByNameAsync(Arg.Any<string>());

            await taxationFormatRepository.DidNotReceive().AddAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateTaxationFormatAsync_WhenNameAlreadyExists_ThrowsTaxationFormatNameAlreadyExists()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var requestDto = new CreateTaxationFormatRequest
            {
                Name = "Flat-rate tax",
                Description = "Flat-rate taxation"
            };

            taxationFormatRepository.GetByNameAsync(requestDto.Name).Returns(CreateTaxationFormat(2, requestDto.Name));

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.CreateTaxationFormatAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowTaxationFormatNameAlreadyExists());

            // Assert
            await taxationFormatRepository.Received(1).GetByNameAsync(requestDto.Name);

            await taxationFormatRepository.DidNotReceive().AddAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateTaxationFormatAsync_WhenAddAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var requestDto = new CreateTaxationFormatRequest
            {
                Name = "Flat-rate tax",
                Description = "Flat-rate taxation"
            };

            taxationFormatRepository.GetByNameAsync(requestDto.Name).Returns((TaxationFormat?)null);
            taxationFormatRepository.AddAsync(Arg.Any<TaxationFormat>()).Returns((TaxationFormat?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.CreateTaxationFormatAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await taxationFormatRepository.Received(1).AddAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateTaxationFormatAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var requestDto = new CreateTaxationFormatRequest
            {
                Name = "Flat-rate tax",
                Description = "Flat-rate taxation"
            };

            taxationFormatRepository.GetByNameAsync(requestDto.Name).Returns((TaxationFormat?)null);
            taxationFormatRepository.AddAsync(Arg.Any<TaxationFormat>()).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatService.CreateTaxationFormatAsync(requestDto));

            // Assert
            await taxationFormatRepository.Received(1).AddAsync(Arg.Any<TaxationFormat>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WithValidIdAndRequest_ReturnsTaxationFormatResponse()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var existing = CreateTaxationFormat(id, "Flat-rate tax", "Flat-rate taxation");

            var requestDto = new UpdateTaxationFormatRequest
            {
                Name = "KATA",
                Description = "Fixed-rate tax for small taxpayers"
            };

            taxationFormatRepository.GetByIdAsync(id).Returns(existing);
            taxationFormatRepository.GetByNameAsync("KATA").Returns((TaxationFormat?)null);
            taxationFormatRepository.UpdateAsync(Arg.Any<TaxationFormat>()).Returns(callInfo => callInfo.Arg<TaxationFormat>());

            // Act
            var result = await taxationFormatService.UpdateTaxationFormatAsync(id, requestDto);

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.Received(1).UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.NotNull(result);
            Assert.IsType<TaxationFormatResponse>(result);
            Assert.Equal(id, result.Id);
            Assert.Equal(requestDto.Name, result.Name);
            Assert.Equal(requestDto.Description, result.Description);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WithNameOnly_UpdatesOnlyName()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var existing = CreateTaxationFormat(id, "Flat-rate tax", "Flat-rate taxation");

            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA" };

            taxationFormatRepository.GetByIdAsync(id).Returns(existing);
            taxationFormatRepository.GetByNameAsync("KATA").Returns((TaxationFormat?)null);
            taxationFormatRepository.UpdateAsync(Arg.Any<TaxationFormat>()).Returns(callInfo => callInfo.Arg<TaxationFormat>());

            // Act
            var result = await taxationFormatService.UpdateTaxationFormatAsync(id, requestDto);

            // Assert
            await taxationFormatRepository.Received(1).UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.NotNull(result);
            Assert.Equal("KATA", result.Name);
            Assert.Equal("Flat-rate taxation", result.Description);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WithDescriptionOnly_UpdatesOnlyDescription()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var existing = CreateTaxationFormat(id, "Flat-rate tax", "Flat-rate taxation");

            var requestDto = new UpdateTaxationFormatRequest { Description = "Fixed-rate tax for small taxpayers" };

            taxationFormatRepository.GetByIdAsync(id).Returns(existing);
            taxationFormatRepository.UpdateAsync(Arg.Any<TaxationFormat>()).Returns(callInfo => callInfo.Arg<TaxationFormat>());

            // Act
            var result = await taxationFormatService.UpdateTaxationFormatAsync(id, requestDto);

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByNameAsync(Arg.Any<string>());

            await taxationFormatRepository.Received(1).UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.NotNull(result);
            Assert.Equal("Flat-rate tax", result.Name);
            Assert.Equal("Fixed-rate tax for small taxpayers", result.Description);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WithSameName_DoesNotCheckNameUniqueness()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var existing = CreateTaxationFormat(id, "Flat-rate tax", "Flat-rate taxation");

            var requestDto = new UpdateTaxationFormatRequest
            {
                Name = "Flat-rate tax",
                Description = "Fixed-rate tax for small taxpayers"
            };

            taxationFormatRepository.GetByIdAsync(id).Returns(existing);
            taxationFormatRepository.UpdateAsync(Arg.Any<TaxationFormat>()).Returns(callInfo => callInfo.Arg<TaxationFormat>());

            // Act
            var result = await taxationFormatService.UpdateTaxationFormatAsync(id, requestDto);

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByNameAsync(Arg.Any<string>());

            await taxationFormatRepository.Received(1).UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.NotNull(result);
            Assert.Equal("Flat-rate tax", result.Name);
            Assert.Equal("Fixed-rate tax for small taxpayers", result.Description);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WhenNoValuesProvided_ReturnsNull()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var requestDto = new UpdateTaxationFormatRequest
            {
                Name = null,
                Description = null
            };

            // Act
            var result = await taxationFormatService.UpdateTaxationFormatAsync(1, requestDto);

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await taxationFormatRepository.DidNotReceive().UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task UpdateTaxationFormatAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA" };

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.UpdateTaxationFormatAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await taxationFormatRepository.DidNotReceive().UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        public static TheoryData<UpdateTaxationFormatRequest> InvalidUpdateTaxationFormatRequests = new TheoryData<UpdateTaxationFormatRequest>
        {
            new UpdateTaxationFormatRequest { Name = "", Description = null },
            new UpdateTaxationFormatRequest { Name = " ", Description = null },
            new UpdateTaxationFormatRequest { Name = null, Description = "" },
            new UpdateTaxationFormatRequest { Name = null, Description = "\n" },
            new UpdateTaxationFormatRequest { Name = "KATA", Description = " " },
            new UpdateTaxationFormatRequest { Name = " ", Description = "Fixed-rate tax for small taxpayers" }
        };

        [Theory]
        [MemberData(nameof(InvalidUpdateTaxationFormatRequests))]
        public async Task UpdateTaxationFormatAsync_WithInvalidFields_ThrowsInvalidArgument(UpdateTaxationFormatRequest requestDto)
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.UpdateTaxationFormatAsync(1, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await taxationFormatRepository.DidNotReceive().UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WhenTaxationFormatNotFound_ThrowsNotFound()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 99;
            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA" };

            taxationFormatRepository.GetByIdAsync(id).Returns((TaxationFormat?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.UpdateTaxationFormatAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.DidNotReceive().UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WhenNameAlreadyExists_ThrowsTaxationFormatNameAlreadyExists()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var existing = CreateTaxationFormat(id, "Flat-rate tax");
            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA" };

            taxationFormatRepository.GetByIdAsync(id).Returns(existing);
            taxationFormatRepository.GetByNameAsync("KATA").Returns(CreateTaxationFormat(2, "KATA"));

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.UpdateTaxationFormatAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowTaxationFormatNameAlreadyExists());

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.Received(1).GetByNameAsync("KATA");

            await taxationFormatRepository.DidNotReceive().UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WhenUpdateAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var existing = CreateTaxationFormat(id);
            var requestDto = new UpdateTaxationFormatRequest { Description = "Fixed-rate tax for small taxpayers" };

            taxationFormatRepository.GetByIdAsync(id).Returns(existing);
            taxationFormatRepository.UpdateAsync(Arg.Any<TaxationFormat>()).Returns((TaxationFormat?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.UpdateTaxationFormatAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await taxationFormatRepository.Received(1).UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateTaxationFormatAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;
            var requestDto = new UpdateTaxationFormatRequest { Name = "KATA" };

            taxationFormatRepository.GetByIdAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatService.UpdateTaxationFormatAsync(id, requestDto));

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.DidNotReceive().UpdateAsync(Arg.Any<TaxationFormat>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteTaxationFormatAsync_WithValidIdAndExistingTaxationFormat_ReturnsTrue()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;

            taxationFormatRepository.GetByIdAsync(id).Returns(CreateTaxationFormat(id));
            taxationFormatRepository.SoftDeleteAsync(id).Returns(true);

            // Act
            var result = await taxationFormatService.SoftDeleteTaxationFormatAsync(id);

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.Received(1).SoftDeleteAsync(id);

            Assert.True(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteTaxationFormatAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.SoftDeleteTaxationFormatAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await taxationFormatRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await taxationFormatRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteTaxationFormatAsync_WhenTaxationFormatNotFound_ThrowsNotFound()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 99;

            taxationFormatRepository.GetByIdAsync(id).Returns((TaxationFormat?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.SoftDeleteTaxationFormatAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteTaxationFormatAsync_WhenTaxationFormatIsAlreadyDeleted_ThrowsRecordAlreadyDeleted()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;

            var taxationFormat = CreateTaxationFormat(id);
            taxationFormat.IsDeleted = true;

            taxationFormatRepository.GetByIdAsync(id).Returns(taxationFormat);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => taxationFormatService.SoftDeleteTaxationFormatAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteTaxationFormatAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var taxationFormatService = new TaxationFormatService(taxationFormatRepository);

            int id = 1;

            taxationFormatRepository.GetByIdAsync(id).Returns(CreateTaxationFormat(id));
            taxationFormatRepository.SoftDeleteAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => taxationFormatService.SoftDeleteTaxationFormatAsync(id));

            // Assert
            await taxationFormatRepository.Received(1).GetByIdAsync(id);

            await taxationFormatRepository.Received(1).SoftDeleteAsync(id);

            Assert.Equal("Database error", exception.Message);
        }
    }
}
