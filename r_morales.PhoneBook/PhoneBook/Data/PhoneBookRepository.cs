using Microsoft.EntityFrameworkCore;

namespace PhoneBook.Data;
internal class PhoneBookRepository
{
    private readonly DbContextOptions _options;
    public PhoneBookRepository(DbContextOptions options)
    {
        _options = options;
    }
}

