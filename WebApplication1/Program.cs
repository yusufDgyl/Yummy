using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Yummy.WebApi.Context;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Mapping;
using Yummy.WebApi.Repository;
using Yummy.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<GeneralMapping>();
});


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>();


builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
builder.Services.AddScoped<IBookingService, BookingService>();

// IGeneralService'ten kalýtým alan bütün service class'larýmý bu yöntem ile DI Container'a ekledim.

builder.Services.Scan(scan => scan
    .FromAssemblies(Assembly.GetExecutingAssembly())
    .AddClasses(classes => classes.AssignableTo(typeof(IGeneralService<,,>)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());

// IMessageService'ten kalýtým alan bütün service class'larýmý bu yöntem ile DI Container'a ekledim.

builder.Services.Scan(scan => scan
    .FromAssemblies(Assembly.GetExecutingAssembly())
    .AddClasses(classes => classes.AssignableTo(typeof(IMessageService<>)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
