using FluentStep.DAL.Data;
using FluentStep.Extensions;
using FluentStep.Middlewares;
using Microsoft.EntityFrameworkCore;

namespace FluentStep;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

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
            sendData.SeedSampleSectionsAsync().GetAwaiter().GetResult();
        }

        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
