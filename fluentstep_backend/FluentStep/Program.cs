using FluentStep.DAL.Caching;
using FluentStep.DAL.Data;
using FluentStep.Extensions;
using FluentStep.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace FluentStep;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var webRoot = string.IsNullOrWhiteSpace(builder.Environment.WebRootPath)
            ? Path.Combine(builder.Environment.ContentRootPath, "wwwroot")
            : builder.Environment.WebRootPath;
        var uploadsRoot = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(uploadsRoot);
        builder.Environment.WebRootPath = webRoot;

        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddJwtAuthentication(builder.Configuration);
        builder.Services.AddSwaggerWithJwt();

        var app = builder.Build();

        if (!app.Environment.IsEnvironment("Testing"))
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var dbContext = services.GetRequiredService<FsaDbContext>();
            dbContext.Database.Migrate();
            var sendData = services.GetRequiredService<SendData>();
            var seeded = sendData.SeedSampleSectionsAsync().GetAwaiter().GetResult();
            if (seeded)
            {
                var cache = services.GetService<ICacheService>();
                if (cache is not null)
                {
                    cache.RemoveByPrefixAsync("courses:").GetAwaiter().GetResult();
                    cache.RemoveByPrefixAsync("levels:").GetAwaiter().GetResult();
                    cache.RemoveByPrefixAsync("tests:").GetAwaiter().GetResult();
                }
            }
        }

        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseCors();
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uploadsRoot),
            RequestPath = "/uploads"
        });

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
