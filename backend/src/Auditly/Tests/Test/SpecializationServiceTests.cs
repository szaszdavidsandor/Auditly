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
    public class SpecializationServiceTests
    {
        private ISpecializationRepository specializationRepository = Substitute.For<ISpecializationRepository>();

        private static Specialization CreateSpecialization(int id = 1, string name = "Tax Consulting", string? description = "Tax related consulting services")
        {
            return new Specialization
            {
                Id = id,
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static void AssertResponseMatches(Specialization expected, SpecializationResponse? actual)
        {
            Assert.NotNull(actual);
            Assert.IsType<SpecializationResponse>(actual);
            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        [Fact]
        public async Task GetAllSpecializationsAsync_ReturnsListOfSpecializationResponse()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var specializations = new List<Specialization>
            {
                CreateSpecialization(1, "Tax Consulting", "Tax related consulting services"),
                CreateSpecialization(2, "Payroll", "Payroll management")
            };

            specializationRepository.GetAllAsync().Returns(specializations);

            // Act
            var result = await specializationService.GetAllSpecializationsAsync();
            var actual = result.ToList();

            // Assert
            await specializationRepository.Received(1).GetAllAsync();

            Assert.IsAssignableFrom<IEnumerable<SpecializationResponse?>>(result);
            Assert.Equal(specializations.Count, actual.Count);

            for (int i = 0; i < specializations.Count; i++)
                AssertResponseMatches(specializations[i], actual[i]);
        }

        [Fact]
        public async Task GetAllSpecializationsAsync_WhenNoSpecializationsExist_ReturnsEmptyList()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            specializationRepository.GetAllAsync().Returns(new List<Specialization>());

            // Act
            var result = await specializationService.GetAllSpecializationsAsync();

            // Assert
            await specializationRepository.Received(1).GetAllAsync();
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<SpecializationResponse>>(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllSpecializationsAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            specializationRepository.GetAllAsync().Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationService.GetAllSpecializationsAsync());

            // Assert
            await specializationRepository.Received(1).GetAllAsync();

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task GetSpecializationByIdAsync_WithValidId_ReturnsSpecializationResponse()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var specialization = CreateSpecialization();

            int specializationId = 1;

            specializationRepository.GetByIdAsync(specializationId).Returns(specialization);

            // Act
            var result = await specializationService.GetSpecializationByIdAsync(specializationId);

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(specializationId);

            AssertResponseMatches(specialization, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task GetSpecializationByIdAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.GetSpecializationByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await specializationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetSpecializationByIdAsync_WhenSpecializationNotFound_ThrowsNotFound()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 99;

            specializationRepository.GetByIdAsync(id).Returns((Specialization?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.GetSpecializationByIdAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task GetSpecializationByIdAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            specializationRepository.GetByIdAsync(1).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationService.GetSpecializationByIdAsync(1));

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(1);

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task CreateSpecializationAsync_WithValidRequest_ReturnsSpecializationResponse()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var requestDto = new CreateSpecializationRequest
            {
                Name = "Tax Consulting",
                Description = "Tax related consulting services"
            };

            var createdSpecialization = CreateSpecialization(1, requestDto.Name, requestDto.Description);

            specializationRepository.GetByNameAsync(requestDto.Name).Returns((Specialization?)null);
            specializationRepository.AddAsync(Arg.Any<Specialization>()).Returns(createdSpecialization);

            // Act
            var result = await specializationService.CreateSpecializationAsync(requestDto);

            // Assert
            await specializationRepository.Received(1).GetByNameAsync(requestDto.Name);

            await specializationRepository.Received(1).AddAsync(Arg.Any<Specialization>());

            AssertResponseMatches(createdSpecialization, result);
        }

        public static TheoryData<CreateSpecializationRequest?> InvalidCreateSpecializationRequests = new TheoryData<CreateSpecializationRequest?>
        {
            null,
            new CreateSpecializationRequest { Name = null!, Description = "Tax related consulting services" },
            new CreateSpecializationRequest { Name = "", Description = "Tax related consulting services" },
            new CreateSpecializationRequest { Name = " ", Description = "Tax related consulting services" },
            new CreateSpecializationRequest { Name = "Tax Consulting", Description = null },
            new CreateSpecializationRequest { Name = "Tax Consulting", Description = "" },
            new CreateSpecializationRequest { Name = "Tax Consulting", Description = "\t" }
        };

        [Theory]
        [MemberData(nameof(InvalidCreateSpecializationRequests))]
        public async Task CreateSpecializationAsync_WithInvalidFields_ThrowsInvalidArgument(CreateSpecializationRequest? requestDto)
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.CreateSpecializationAsync(requestDto!));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await specializationRepository.DidNotReceive().GetByNameAsync(Arg.Any<string>());

            await specializationRepository.DidNotReceive().AddAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateSpecializationAsync_WhenNameAlreadyExists_ThrowsSpecializationNameAlreadyExists()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var requestDto = new CreateSpecializationRequest
            {
                Name = "Tax Consulting",
                Description = "Tax related consulting services"
            };

            specializationRepository.GetByNameAsync(requestDto.Name).Returns(CreateSpecialization(2, requestDto.Name));

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.CreateSpecializationAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowSpecializationNameAlreadyExists());

            // Assert
            await specializationRepository.Received(1).GetByNameAsync(requestDto.Name);

            await specializationRepository.DidNotReceive().AddAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateSpecializationAsync_WhenAddAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var requestDto = new CreateSpecializationRequest
            {
                Name = "Tax Consulting",
                Description = "Tax related consulting services"
            };

            specializationRepository.GetByNameAsync(requestDto.Name).Returns((Specialization?)null);
            specializationRepository.AddAsync(Arg.Any<Specialization>()).Returns((Specialization?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.CreateSpecializationAsync(requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await specializationRepository.Received(1).AddAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task CreateSpecializationAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var requestDto = new CreateSpecializationRequest
            {
                Name = "Tax Consulting",
                Description = "Tax related consulting services"
            };

            specializationRepository.GetByNameAsync(requestDto.Name).Returns((Specialization?)null);
            specializationRepository.AddAsync(Arg.Any<Specialization>()).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationService.CreateSpecializationAsync(requestDto));

            // Assert
            await specializationRepository.Received(1).AddAsync(Arg.Any<Specialization>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WithValidIdAndRequest_ReturnsSpecializationResponse()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var existing = CreateSpecialization(id, "Tax Consulting", "Tax related consulting services");

            var requestDto = new UpdateSpecializationRequest
            {
                Name = "Payroll",
                Description = "Payroll management"
            };

            specializationRepository.GetByIdAsync(id).Returns(existing);
            specializationRepository.GetByNameAsync("Payroll").Returns((Specialization?)null);
            specializationRepository.UpdateAsync(Arg.Any<Specialization>()).Returns(callInfo => callInfo.Arg<Specialization>());

            // Act
            var result = await specializationService.UpdateSpecializationAsync(id, requestDto);

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.Received(1).UpdateAsync(Arg.Any<Specialization>());

            Assert.NotNull(result);
            Assert.IsType<SpecializationResponse>(result);
            Assert.Equal(id, result.Id);
            Assert.Equal(requestDto.Name, result.Name);
            Assert.Equal(requestDto.Description, result.Description);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WithNameOnly_UpdatesOnlyName()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var existing = CreateSpecialization(id, "Tax Consulting", "Tax related consulting services");

            var requestDto = new UpdateSpecializationRequest { Name = "Payroll" };

            specializationRepository.GetByIdAsync(id).Returns(existing);
            specializationRepository.GetByNameAsync("Payroll").Returns((Specialization?)null);
            specializationRepository.UpdateAsync(Arg.Any<Specialization>()).Returns(callInfo => callInfo.Arg<Specialization>());

            // Act
            var result = await specializationService.UpdateSpecializationAsync(id, requestDto);

            // Assert
            await specializationRepository.Received(1).UpdateAsync(Arg.Any<Specialization>());

            Assert.NotNull(result);
            Assert.Equal("Payroll", result.Name);
            Assert.Equal("Tax related consulting services", result.Description);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WithDescriptionOnly_UpdatesOnlyDescription()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var existing = CreateSpecialization(id, "Tax Consulting", "Tax related consulting services");

            var requestDto = new UpdateSpecializationRequest { Description = "Payroll management" };

            specializationRepository.GetByIdAsync(id).Returns(existing);
            specializationRepository.UpdateAsync(Arg.Any<Specialization>()).Returns(callInfo => callInfo.Arg<Specialization>());

            // Act
            var result = await specializationService.UpdateSpecializationAsync(id, requestDto);

            // Assert
            await specializationRepository.DidNotReceive().GetByNameAsync(Arg.Any<string>());

            await specializationRepository.Received(1).UpdateAsync(Arg.Any<Specialization>());

            Assert.NotNull(result);
            Assert.Equal("Tax Consulting", result.Name);
            Assert.Equal("Payroll management", result.Description);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WithSameName_DoesNotCheckNameUniqueness()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var existing = CreateSpecialization(id, "Tax Consulting", "Tax related consulting services");

            var requestDto = new UpdateSpecializationRequest
            {
                Name = "Tax Consulting",
                Description = "Payroll management"
            };

            specializationRepository.GetByIdAsync(id).Returns(existing);
            specializationRepository.UpdateAsync(Arg.Any<Specialization>()).Returns(callInfo => callInfo.Arg<Specialization>());

            // Act
            var result = await specializationService.UpdateSpecializationAsync(id, requestDto);

            // Assert
            await specializationRepository.DidNotReceive().GetByNameAsync(Arg.Any<string>());

            await specializationRepository.Received(1).UpdateAsync(Arg.Any<Specialization>());

            Assert.NotNull(result);
            Assert.Equal("Tax Consulting", result.Name);
            Assert.Equal("Payroll management", result.Description);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WhenNoValuesProvided_ReturnsNull()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var requestDto = new UpdateSpecializationRequest
            {
                Name = null,
                Description = null
            };

            // Act
            var result = await specializationService.UpdateSpecializationAsync(1, requestDto);

            // Assert
            await specializationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await specializationRepository.DidNotReceive().UpdateAsync(Arg.Any<Specialization>());

            Assert.Null(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task UpdateSpecializationAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            var requestDto = new UpdateSpecializationRequest { Name = "Payroll" };

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.UpdateSpecializationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await specializationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await specializationRepository.DidNotReceive().UpdateAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        public static TheoryData<UpdateSpecializationRequest> InvalidUpdateSpecializationRequests = new TheoryData<UpdateSpecializationRequest>
        {
            new UpdateSpecializationRequest { Name = "", Description = null },
            new UpdateSpecializationRequest { Name = " ", Description = null },
            new UpdateSpecializationRequest { Name = null, Description = "" },
            new UpdateSpecializationRequest { Name = null, Description = "\n" },
            new UpdateSpecializationRequest { Name = "Payroll", Description = " " },
            new UpdateSpecializationRequest { Name = " ", Description = "Payroll management" }
        };

        [Theory]
        [MemberData(nameof(InvalidUpdateSpecializationRequests))]
        public async Task UpdateSpecializationAsync_WithInvalidFields_ThrowsInvalidArgument(UpdateSpecializationRequest requestDto)
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.UpdateSpecializationAsync(1, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await specializationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await specializationRepository.DidNotReceive().UpdateAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WhenSpecializationNotFound_ThrowsNotFound()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 99;
            var requestDto = new UpdateSpecializationRequest { Name = "Payroll" };

            specializationRepository.GetByIdAsync(id).Returns((Specialization?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.UpdateSpecializationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.DidNotReceive().UpdateAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WhenNameAlreadyExists_ThrowsSpecializationNameAlreadyExists()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var existing = CreateSpecialization(id, "Tax Consulting");
            var requestDto = new UpdateSpecializationRequest { Name = "Payroll" };

            specializationRepository.GetByIdAsync(id).Returns(existing);
            specializationRepository.GetByNameAsync("Payroll").Returns(CreateSpecialization(2, "Payroll"));

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.UpdateSpecializationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowSpecializationNameAlreadyExists());

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.Received(1).GetByNameAsync("Payroll");

            await specializationRepository.DidNotReceive().UpdateAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WhenUpdateAsyncReturnsNull_ThrowsInvalidOperation()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var existing = CreateSpecialization(id);
            var requestDto = new UpdateSpecializationRequest { Description = "Payroll management" };

            specializationRepository.GetByIdAsync(id).Returns(existing);
            specializationRepository.UpdateAsync(Arg.Any<Specialization>()).Returns((Specialization?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.UpdateSpecializationAsync(id, requestDto));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            await specializationRepository.Received(1).UpdateAsync(Arg.Any<Specialization>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task UpdateSpecializationAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;
            var requestDto = new UpdateSpecializationRequest { Name = "Payroll" };

            specializationRepository.GetByIdAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationService.UpdateSpecializationAsync(id, requestDto));

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.DidNotReceive().UpdateAsync(Arg.Any<Specialization>());

            Assert.Equal("Database error", exception.Message);
        }

        [Fact]
        public async Task SoftDeleteSpecializationAsync_WithValidIdAndExistingSpecialization_ReturnsTrue()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;

            specializationRepository.GetByIdAsync(id).Returns(CreateSpecialization(id));
            specializationRepository.SoftDeleteAsync(id).Returns(true);

            // Act
            var result = await specializationService.SoftDeleteSpecializationAsync(id);

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.Received(1).SoftDeleteAsync(id);

            Assert.True(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task SoftDeleteSpecializationAsync_WithIdLessThanOrEqualToZero_ThrowsInvalidArgument(int id)
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.SoftDeleteSpecializationAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            await specializationRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>());

            await specializationRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteSpecializationAsync_WhenSpecializationNotFound_ThrowsNotFound()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 99;

            specializationRepository.GetByIdAsync(id).Returns((Specialization?)null);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.SoftDeleteSpecializationAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteSpecializationAsync_WhenSpecializationIsAlreadyDeleted_ThrowsRecordAlreadyDeleted()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;

            var specialization = CreateSpecialization(id);
            specialization.IsDeleted = true;

            specializationRepository.GetByIdAsync(id).Returns(specialization);

            // Act
            var exception = await Assert.ThrowsAsync<ErrorResponse>(() => specializationService.SoftDeleteSpecializationAsync(id));

            var expected = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.DidNotReceive().SoftDeleteAsync(Arg.Any<int>());

            Assert.Equal(expected.StatusCode, exception.StatusCode);
            Assert.Equal(expected.Message, exception.Message);
        }

        [Fact]
        public async Task SoftDeleteSpecializationAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var specializationService = new SpecializationService(specializationRepository);

            int id = 1;

            specializationRepository.GetByIdAsync(id).Returns(CreateSpecialization(id));
            specializationRepository.SoftDeleteAsync(id).Throws(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => specializationService.SoftDeleteSpecializationAsync(id));

            // Assert
            await specializationRepository.Received(1).GetByIdAsync(id);

            await specializationRepository.Received(1).SoftDeleteAsync(id);

            Assert.Equal("Database error", exception.Message);
        }
    }
}
