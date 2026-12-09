using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;

namespace PhoneBook.Data;

internal class PhoneBookContext(DbContextOptions<PhoneBookContext> options) : DbContext(options)
{
    public DbSet<Contact> Contacts { get; set; }
}
