#region Usings
using System.Linq.Expressions;
using Domain.Entities;
using Domain.Interfaces.Generics;
using Domain.Interfaces.Repositories;
using Infraestructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
#endregion

namespace Test.Infraestructure.Messaging
{
	public class AntifraudConsumerTest
	{
        [Fact]
        public void ProcessTransaction_Should_Approve_When_Value_Less_Than_2000_And_Total_Not_Exceeded()
        {
            // Arrange
            var fakeTransaction = new Transactions
            {
                TransactionExternalId = Guid.NewGuid(),
                Value = 1000,
                CreatedAt = DateTime.UtcNow
            };

            var repo = new Mock<ITransactionsRepository>();
            repo.Setup(r => r.Find(It.IsAny<Expression<Func<Transactions, bool>>>()))
                .Returns(new[] { fakeTransaction }.AsQueryable());

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.Transactions).Returns(repo.Object);

            var logger = new Mock<ILogger<AntiFraudConsumer>>();

            var consumer = new AntiFraudConsumer(
                Options.Create(new KafkaSettings { BootstrapServers = "fake", TopicPending = "fake" }),
                logger.Object,
                Mock.Of<IServiceScopeFactory>()
            );

            // Act
            consumer.ProcessTransaction(fakeTransaction, mockUow.Object);

            // Assert
            Assert.Equal("approved", fakeTransaction.Status);
            repo.Verify(r => r.Update(It.IsAny<Transactions>()), Times.Once);
            mockUow.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public void ProcessTransaction_Should_Reject_When_Value_Greater_Than_2000()
        {
            // Arrange
            var fakeTransaction = new Transactions
            {
                TransactionExternalId = Guid.NewGuid(),
                Value = 5000,
                CreatedAt = DateTime.UtcNow
            };

            var repo = new Mock<ITransactionsRepository>();
            repo.Setup(r => r.Find(It.IsAny<Expression<Func<Transactions, bool>>>()))
                .Returns(new[] { fakeTransaction }.AsQueryable());

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.Transactions).Returns(repo.Object);

            var logger = new Mock<ILogger<AntiFraudConsumer>>();

            var consumer = new AntiFraudConsumer(
                Options.Create(new KafkaSettings { BootstrapServers = "fake", TopicPending = "fake" }),
                logger.Object,
                Mock.Of<IServiceScopeFactory>()
            );

            // Act
            consumer.ProcessTransaction(fakeTransaction, mockUow.Object);

            // Assert
            Assert.Equal("rejected", fakeTransaction.Status);
        }

        [Fact]
        public void ProcessTransaction_Should_LogWarning_When_Transaction_Not_Found()
        {
            // Arrange
            var fakeTransaction = new Transactions
            {
                TransactionExternalId = Guid.NewGuid(),
                Value = 1000,
                CreatedAt = DateTime.UtcNow
            };

            var repo = new Mock<ITransactionsRepository>();
            repo.Setup(r => r.Find(It.IsAny<Expression<Func<Transactions, bool>>>()))
                .Returns(Enumerable.Empty<Transactions>().AsQueryable());

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.Transactions).Returns(repo.Object);

            var logger = new Mock<ILogger<AntiFraudConsumer>>();

            var consumer = new AntiFraudConsumer(
                Options.Create(new KafkaSettings { BootstrapServers = "fake", TopicPending = "fake" }),
                logger.Object,
                Mock.Of<IServiceScopeFactory>()
            );

            // Act
            consumer.ProcessTransaction(fakeTransaction, mockUow.Object);

            // Assert
            repo.Verify(r => r.Update(It.IsAny<Transactions>()), Times.Never);
            mockUow.Verify(u => u.Complete(), Times.Never);
            logger.Verify(
                l => l.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Transaction not found")),
                    (Exception?)null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()
                ),
                Times.Once
            );
        }
    }
}