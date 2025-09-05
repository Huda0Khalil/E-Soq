using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OrderService.Data;
using OrderService.Data.SettingsData;
using OrderService.Repository;
using OrderService.Services;
using OrderService.Services.BackgroundServices;
using OrderService.Services.HttpClients.Implimintations;
using OrderService.Services.HttpClients.Interfaces;
using OrderService.Services.RabbitMq;
using System.Text;
using System.Text.Json.Serialization; // Ensure this namespace matches where ApplicationDbContext is defined  

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseNpgsql(connectionString));
// Add services to the container.  

builder.Services.AddControllers().AddJsonOptions(option =>
{
    option.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
    option.JsonSerializerOptions.PropertyNamingPolicy = null;
});
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = "https://localhost:7216/";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        };
        options.RequireHttpsMetadata = true;
        options.Audience = "api1";
    });
builder.Services.AddAuthorization();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle  
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
{
    Title = "Order API",
    Version = "v1"
});
c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
{
    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
    Description = "Please enter token",
    Name = "Authorization",
    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
    Scheme = "bearer"
});
c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
{
    { new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Reference = new Microsoft.OpenApi.Models.OpenApiReference
            {
                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        new string[] {}
    } });

});
//add http clients
builder.Services.AddHttpClient("ICartServiceClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ICartServiceClient:BaseUrl"]);
});
builder.Services.AddHttpClient("IProductServiceClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["IProductServiceClient:BaseUrl"]);
});
//add services
builder.Services.AddScoped<ICartServiceClient, CartServiceClient>();
builder.Services.AddScoped<IProductServiceClient, ProductServiceClient>();
builder.Services.AddScoped<IOrderService, OrderManagementService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMq")
);
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<RabbitMqSettings>>().Value);
builder.Services.AddSingleton<RabbitMqProducerService>(); // <-- ADD THIS
builder.Services.AddHostedService<OutboxPublisherService>();
builder.Services.AddHostedService<StockResponseConsumer>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
var app = builder.Build();
app.UseCors("AllowAngularApp");

// Configure the HTTP request pipeline.  
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("https://localhost:7216/swagger/v1/swagger.json", "Order API V1");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
