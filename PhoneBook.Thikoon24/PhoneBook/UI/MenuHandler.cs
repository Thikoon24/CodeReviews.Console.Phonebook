using PhoneBook.Services;

namespace PhoneBook.UI;

internal class MenuHandler(PhoneBookService phoneBookController)
{
    private readonly PhoneBookService _phoneBookController = phoneBookController;

    public async Task RunAsync()
    {

    }
}
