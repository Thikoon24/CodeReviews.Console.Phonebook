using PhoneBook.Data;

namespace PhoneBook.Services;

internal class PhoneBookService(PhoneBookRepository phoneBookRepository)
{
    private readonly PhoneBookRepository _phoneBookRepository = phoneBookRepository;
}
