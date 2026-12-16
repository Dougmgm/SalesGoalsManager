using SalesGoalsManager.Api.Middlewares;
using SalesGoalsManager.Application.DependencyInjection;
using SalesGoalsManager.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Os DTOs têm propriedades string não anuláveis (ex.: Id). Sem isso o ASP.NET as tornaria [Required]
// e um POST sem Id seria barrado antes de chegar às validações de negócio.
builder.Services.AddControllers(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration.GetConnectionString("SalesGoalsManagerConnectionString")
        ?? throw new InvalidOperationException("Connection string 'SalesGoalsManagerConnectionString' não configurada."));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
