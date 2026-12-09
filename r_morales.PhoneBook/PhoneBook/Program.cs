using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PhoneBook.Data;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("PhoneBook")
    ?? throw new InvalidOperationException("Missing PhoneBook connection string.");

var options = new DbContextOptionsBuilder<PhoneBookContext>()
    .UseSqlServer(connectionString)
    .Options;

var repository = new PhoneBookRepository(options);