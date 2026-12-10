using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PhoneBook.Data;

internal class PhoneBookContextFactory : IDesignTimeDbContextFactory<PhoneBookContext>
{
    public PhoneBookContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing DefaultConnection.");

        var options = new DbContextOptionsBuilder<PhoneBookContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new PhoneBookContext(options);
    }
}