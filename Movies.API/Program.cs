using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Movies.API.Extensions;
using Movies.API.Middleware;
using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Data;
using Movies.Data.Repositories;
using Movies.Services;
using Scalar.AspNetCore;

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
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddSingleton(TimeProvider.System);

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
            builder.Services.AddOpenApi("v1", options => options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Info.Title = "Movies API";
                document.Info.Version = "v1";
                document.Info.Description = "API for movies, actors, reviews and genres.";
                return Task.CompletedTask;
            }));
            builder.Services.AddOpenApi("v2", options => options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Info.Title = "Movies API";
                document.Info.Version = "v2";
                document.Info.Description = "v2 renames duration to durationInMinutes and includes genres for movies.";
                return Task.CompletedTask;
            }));

            var app = builder.Build();
            app.UseExceptionHandler();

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

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
