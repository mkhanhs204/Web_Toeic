using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FluentStep.DAL.Data;

public class FsaDbContextFactory : IDesignTimeDbContextFactory<FsaDbContext>
{
    public FsaDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost,1433;Database=FSA_DB06;User Id=sa;Password=FluentStep@2026!;MultipleActiveResultSets=true;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<FsaDbContext>();
        optionsBuilder.UseSqlServer(connectionString, b => b.MigrationsAssembly(typeof(FsaDbContext).Assembly.FullName));

        return new FsaDbContext(optionsBuilder.Options);
    }
}
