using PhoneBook.Data;

namespace PhoneBook.Controllers;

internal class PhoneBookController
{
    private readonly PhoneBookRepository _phoneBookRepository;
    public PhoneBookController(PhoneBookRepository phoneBookRepository)
    {
        _phoneBookRepository = phoneBookRepository;
    }
}
