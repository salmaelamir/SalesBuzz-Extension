using Microsoft.EntityFrameworkCore;
using SalesBuzz.Shared.Authorization;
using SalesBuzz.Shared.Helpers;
using SalesBuzz.Shared.Middleware;
using SalesBuzz.Shared.OData;
using SalesBuzzExtension.Api.Data;
using SalesBuzz.Shared.Data;

using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLocalization();

builder.Services.AddSalesBuzzCurrentBU();
builder.Services.AddSalesBuzzDb<AppDbContext>(builder.Configuration);
builder.Services.AddSalesBuzzJwt(builder.Configuration);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthorization();
builder.Services.AddSalesBuzzExceptionHandling();
builder.Services.AddMemoryCache();
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SalesBuzzExtension.Api",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token. Example: Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US")
    .AddSupportedUICultures("en-US");

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticHttpContext();
// Token/session validation is intentionally not enabled for the MVP because the
// signup/login flow below creates a JWT but does not create an SA_Sessions row.
// Permissions still come from the SalesBuzz SDK role-permission engine.
app.UseSalesBuzzExceptionHandling();

app.MapControllers();
app.Run();
