using System.Net;
using Application.DTO.Response;
using Application.Exceptions;

namespace Tests.Test
{
    public class GlobalExceptionHandlerTests
    {
        [Fact]
        public void ThrowInvalidArgument_Always_ThrowsBadRequest()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidArgument());

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
            Assert.Equal("Invalid request argument provided.", exception.Message);
        }

        [Fact]
        public void ThrowUnauthorized_Always_ThrowsUnauthorized()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowUnauthorized());

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
            Assert.Equal("You are not authorized to access this resource.", exception.Message);
        }

        [Fact]
        public void ThrowNotFound_Always_ThrowsNotFound()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotFound());

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
            Assert.Equal("The requested resource was not found.", exception.Message);
        }

        [Fact]
        public void ThrowInvalidOperation_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowInvalidOperation());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The operation is not valid in the current state.", exception.Message);
        }

        [Fact]
        public void ThrowNotSupported_Always_ThrowsUnsupportedMediaType()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowNotSupported());

            // Assert
            Assert.Equal(HttpStatusCode.UnsupportedMediaType, exception.StatusCode);
            Assert.Equal("The requested operation or media type is not supported.", exception.Message);
        }

        [Fact]
        public void ThrowEmailAlreadyExists_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowEmailAlreadyExists());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The email is already exists.", exception.Message);
        }

        [Fact]
        public void ThrowTaxNumberAlreadyExists_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowTaxNumberAlreadyExists());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The tax number is already exists.", exception.Message);
        }

        [Fact]
        public void ThrowCompanyNameAlreadyExists_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowCompanyNameAlreadyExists());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The company name already exists.", exception.Message);
        }

        [Fact]
        public void ThrowRegistrationNumberAlreadyExists_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRegistrationNumberAlreadyExists());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The registration number already exists.", exception.Message);
        }

        [Fact]
        public void ThrowSpecializationNameAlreadyExists_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowSpecializationNameAlreadyExists());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The specialization name already exists.", exception.Message);
        }

        [Fact]
        public void ThrowTaxationFormatNameAlreadyExists_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowTaxationFormatNameAlreadyExists());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The taxation format name already exists.", exception.Message);
        }

        [Fact]
        public void ThrowRecordAlreadyDeleted_Always_ThrowsConflict()
        {
            // Act
            var exception = Assert.Throws<ErrorResponse>(() => GlobalExceptionHandler.ThrowRecordAlreadyDeleted());

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
            Assert.Equal("The record is already deleted.", exception.Message);
        }

        [Fact]
        public void Handle_WhenExceptionIsNotErrorResponse_ReturnsInternalServerError()
        {
            // Arrange
            var original = new Exception();

            // Act
            var result = GlobalExceptionHandler.Handle(original);

            // Assert
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
            Assert.Equal("An unexpected error occurred.", result.Message);
        }

        [Fact]
        public void Handle_WhenExceptionIsErrorResponse_ReturnsSameInstance()
        {
            // Arrange
            var errorResponse = new ErrorResponse(HttpStatusCode.NotFound, "Not found.");

            // Act
            var result = GlobalExceptionHandler.Handle(errorResponse);

            // Assert
            Assert.Same(errorResponse, result);
        }

        [Fact]
        public void Handle_WhenExceptionIsNull_ReturnsInternalServerError()
        {
            // Act
            var result = GlobalExceptionHandler.Handle(null);

            var unexpected = GlobalExceptionHandler.HandleUnexpected();

            // Assert
            Assert.Equal(unexpected.StatusCode, result.StatusCode);
            Assert.Equal(unexpected.Message, result.Message);
        }

        [Fact]
        public void HandleUnexpected_Always_ReturnsInternalServerError()
        {
            // Act
            var result = GlobalExceptionHandler.HandleUnexpected();

            // Assert
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
            Assert.Equal("An unexpected error occurred.", result.Message);
        }
    }
}
