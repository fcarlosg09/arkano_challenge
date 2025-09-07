using System;
using Application.ErrorHandler;
using Application.Mediators.TransactionsMD;
using Domain.Dtos;
using MediatR;
using Moq;
using WebApi.Controllers;

namespace Test.WebApi.Controllers
{
	public class TransactionsControllerTests
	{
        private readonly Mock<IMediator> _mockMediator;
        private readonly TransactionsController _controller;

        public TransactionsControllerTests()
        {
            _mockMediator = new Mock<IMediator>();
            _controller = new TransactionsController(_mockMediator.Object);
        }

        [Fact]
        public async Task Create_ShouldReturnResponse_WhenValid()
        {
            // Arrange
            var parametros = new TransactionsCreateAsyncMd.TransactionsCreateAsyncMdCargar
            {
                // simula valores válidos
                Value = 1000,
                TargetAccountId = Guid.NewGuid(),
                SourceAccountId = Guid.NewGuid(),
                TransferTypeId = 1
            };

            var expectedResponse = new ResponseGenericDto
            {
                message = "Created"
            };

            _mockMediator
                .Setup(m => m.Send(parametros, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Create(parametros);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResponse.message, result.message);
            _mockMediator.Verify(m => m.Send(parametros, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Create_ShouldThrowHandlerException_WhenInvalid()
        {
            // Arrange
            var parametros = new TransactionsCreateAsyncMd.TransactionsCreateAsyncMdCargar();

            // Act & Assert
            await Assert.ThrowsAsync<HandlerException>(() => _controller.Create(parametros));
            _mockMediator.Verify(m => m.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task FindById_ShouldReturnDto_WhenValid()
        {
            // Arrange
            var transactionId = Guid.NewGuid();

            var expectedDto = new TransactionsDto
            {
                TransactionExternalId = transactionId,
                Status = "approved",
                Value = 1500
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<TransactionsFindByIdAsyncMd.TransactionsFindByIdAsyncMdCargar>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedDto);

            // Act
            var result = await _controller.FindById(transactionId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("approved", result.Status);
            Assert.Equal(1500, result.Value);
            _mockMediator.Verify(m => m.Send(It.IsAny<TransactionsFindByIdAsyncMd.TransactionsFindByIdAsyncMdCargar>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task FindById_ShouldThrowHandlerException_WhenInvalid()
        {
            // Arrange
            var invalidId = Guid.Empty;

            // Act & Assert
            await Assert.ThrowsAsync<HandlerException>(() => _controller.FindById(invalidId));
            _mockMediator.Verify(m => m.Send(It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}