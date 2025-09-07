#region Usings
using Application.Implementations.Generics;
using Application.Implementations.Repositories;
using Application.Implementations.Services;
using Application.Mediators.TransactionsMD;
using Domain.Interfaces.Generics;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services.Kafka;
using FluentValidation.AspNetCore;
using Infraestructure.Messaging;
using Infraestructure.Persistence.Dapper;
using Infraestructure.Persistence.EntityFrameworkCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApi.Middlewares;
#endregion

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(80);
});
// Add services to the container.

var configuration = builder.Configuration;
builder.Services.AddDbContext<AntifraudChallengeContext>(opt =>
{
    opt.UseNpgsql(configuration.GetConnectionString("ConnectionDatabase"), o => o.MaxBatchSize(1));
});

builder.Services.Configure<ConnectionConfiguration>(configuration.GetSection("ConnectionStrings"));
builder.Services.AddTransient<IFactoryConnection, FactoryConnection>();

// Dependencia MediatR
builder.Services.AddMediatR(typeof(TransactionsCreateAsyncMd.Manejador).Assembly);

builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));

builder.Services.AddControllers()
.AddFluentValidation(cfg => cfg.RegisterValidatorsFromAssemblyContaining<TransactionsCreateAsyncMd>())
.ConfigureApiBehaviorOptions(opt =>
{
    opt.InvalidModelStateResponseFactory = c =>
    {
        var errors = c.ModelState.Values.Where(v => v.Errors.Count > 0)
                            .SelectMany(v => v.Errors).FirstOrDefault()!.ErrorMessage;

        if (!string.IsNullOrEmpty(errors))
        {
            errors = errors.Replace("The value", "El valor").Replace("is not valid", "no es valido");
        }

        return new BadRequestObjectResult(new
        {
            message = errors
        });
    };
});

#region Inyectar repositorios
builder.Services.AddSingleton<KafkaProducer>();
builder.Services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddTransient<ITransactionsRepository, TransactionsRepository>();
builder.Services.AddTransient<ITransactionPublisher, KafkaTransactionPublisher>();
builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
#endregion

builder.Services.AddHostedService<AntiFraudConsumer>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var kafkaSettingsScope = scope.ServiceProvider.GetRequiredService<IOptions<KafkaSettings>>().Value;
        var topicInitializer = new KafkaTopicInitializer(kafkaSettingsScope.BootstrapServers);
        await Task.Delay(10000);
        await topicInitializer.EnsureTopicExistsAsync(kafkaSettingsScope.TopicPending);

        var db = scope.ServiceProvider.GetRequiredService<AntifraudChallengeContext>();
        db.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en inicialización: {ex.Message}");
    }
}


app.Run();