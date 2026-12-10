using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PhoneBook.Controllers;
using PhoneBook.Data;
using PhoneBook.UI;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing PhoneBook connection string.");

var options = new DbContextOptionsBuilder<PhoneBookContext>()
    .UseSqlServer(connectionString)
    .Options;

var repository = new PhoneBookRepository(options);
var controller = new PhoneBookController(repository);
var menuHandler = new MenuHandler(controller);

await menuHandler.RunAsync();