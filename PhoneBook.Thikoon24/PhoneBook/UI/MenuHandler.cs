using PhoneBook.Controllers;

namespace PhoneBook.UI;

internal class MenuHandler
{
    private readonly PhoneBookController _phoneBookController;
    public MenuHandler(PhoneBookController phoneBookController)
    {
        _phoneBookController = phoneBookController;
    }

    public async Task RunAsync()
    {

    }
}
