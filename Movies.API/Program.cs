using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Movies.API.Extensions;
using Movies.API.Middleware;
using Movies.API.OpenApi;
using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;
using Movies.Core.Settings;
using Movies.Data;
using Movies.Data.Repositories;
using Movies.Services;
using Scalar.AspNetCore;
using System.Text;

namespace Movies.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieApiContext") ?? throw new InvalidOperationException("Connection string 'MovieApiContext' not found.");

            // Add services to the container.
            builder.Services.AddDbContext<MovieApiContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
            })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<MovieApiContext>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddSingleton(TimeProvider.System);

            var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
                ?? throw new InvalidOperationException("JwtSettings is missing in configuration.");

            // Fail fast at startup instead of at the first login
            if (jwtSettings.Secret.Length < 32)
                throw new InvalidOperationException("JwtSettings:Secret must be at least 32 characters. Set it in User Secrets.");

            builder.Services.AddSingleton(jwtSettings);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
                    };
                });

            builder.Services.AddAuthorization();

            builder.Services.AddControllers()
                .AddApplicationPart(typeof(Movies.Presentation.AssemblyReference).Assembly);
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            // One OpenAPI document per version (group names v1/v2 from the ApiExplorer)
            builder.Services.AddOpenApi("v1", options =>
            {
                options.AddDocumentTransformer((document, context, ct) =>
                {
                    document.Info.Title = "Movies API";
                    document.Info.Version = "v1";
                    document.Info.Description = "API for movies, actors, reviews and genres.";
                    return Task.CompletedTask;
                });
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            });

            builder.Services.AddOpenApi("v2", options =>
            {
                options.AddDocumentTransformer((document, context, ct) =>
                {
                    document.Info.Title = "Movies API";
                    document.Info.Version = "v2";
                    document.Info.Description = "v2 renames duration to durationInMinutes and includes genres for movies.";
                    return Task.CompletedTask;
                });
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            });

            var app = builder.Build();
            app.UseExceptionHandler();

            // Roles are needed in every environment; the admin is only seeded if configured
            await app.SeedIdentityAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options.AddDocument("v1", "Movies API v1");
                    options.AddDocument("v2", "Movies API v2");
                });
                await app.SeedDataAsync();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
