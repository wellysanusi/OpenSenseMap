using Asp.Versioning;
using ServiceContracts;
using ServiceContracts.External.OpenSenseMap.Mappers;
using Services;
using Services.Mappers;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<OpenSenseMapService>();
builder.Services.AddSingleton<ITokenStore, InMemoryTokenStore>();
builder.Services.AddScoped<IUserRegistration>(sp => sp.GetRequiredService<OpenSenseMapService>());
builder.Services.AddScoped<IUserAuthentication>(sp => sp.GetRequiredService<OpenSenseMapService>());
builder.Services.AddScoped<IUserSignOut>(sp => sp.GetRequiredService<OpenSenseMapService>());
builder.Services.AddScoped<ISenseBoxCreation>(sp => sp.GetRequiredService<OpenSenseMapService>());
builder.Services.AddScoped<ISenseBoxRetrievalById>(sp => sp.GetRequiredService<OpenSenseMapService>());
builder.Services.AddScoped<IOpenSenseMapRequestMapper, OpenSenseMapRequestMapper>();
builder.Services.AddScoped<IOpenSenseMapResponseMapper, OpenSenseMapResponseMapper>();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
}); ;
var apiVersioningBuilder = builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new HeaderApiVersionReader("x-api-version"),
        new UrlSegmentApiVersionReader()
    );
});
apiVersioningBuilder.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
});

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHsts();

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
