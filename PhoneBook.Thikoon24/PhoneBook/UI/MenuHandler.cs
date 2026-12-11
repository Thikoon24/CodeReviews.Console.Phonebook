using PhoneBook.Helpers;
using PhoneBook.Services;
using Spectre.Console;

namespace PhoneBook.UI;

internal class MenuHandler(PhoneBookService phoneBookService)
{
    private readonly PhoneBookService _phoneBookService = phoneBookService;

    public async Task RunAsync()
    {
        while (true)
        {
            var input = UserInput.GetMainMenuInput("Select an option:");

            switch (input)
            {
                case Enums.MainMenuOptions.CreateContact:
                    await HandleCreateContactMenu();
                    break;
                case Enums.MainMenuOptions.ManageContacts:
                    await HandleManageContactsMenu();
                    break;
                case Enums.MainMenuOptions.Exit:
                    AnsiConsole.WriteLine("Exiting application.");
                    return;
            }
        }
    }

    private async Task HandleCreateContactMenu()
    {
        string? name = UserInput.GetValidNameInput("Enter the name of the contact:");
        if (name == null)
        {
            AnsiConsole.Clear();
            return;
        }

        string? email = string.Empty;
        bool validEmail = false;

        while (!validEmail)
        {
            email = UserInput.GetValidEmailInput("Enter the email of the contact:");

            if (email == null)
            {
                AnsiConsole.Clear();
                return;
            }

            if (!await _phoneBookService.IsEmailAvailableAsync(email)) AnsiConsole.MarkupLine("[red]That email is already registered[/]");
            else validEmail = true;
        }

        string? phoneNumber = UserInput.GetValidPhoneNumberInput("Enter the phone number of the contact:", "ES");
        if (phoneNumber == null)
        {
            AnsiConsole.Clear();
            return;
        }

        var addResult = await _phoneBookService.CreateContactAsync(name, email, phoneNumber);

        AnsiConsole.Clear();

        if (addResult.success)
        {
            AnsiConsole.MarkupLine("[green]Contact created succesfully.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]{addResult.errorMessage}[/]");
        }
    }

    private async Task HandleManageContactsMenu()
    {
        while (true)
        {
            var input = UserInput.GetContactMenuInput("Select an option:");

            switch (input)
            {
                case Enums.ContactMenuOptions.ViewAllContacts:
                    AnsiConsole.Clear();
                    await ViewAllContactsMenu();
                    break;
                case Enums.ContactMenuOptions.UpdateContact:
                    AnsiConsole.Clear();
                    await UpdateContactMenu();
                    break;
                case Enums.ContactMenuOptions.DeleteContact:
                    AnsiConsole.Clear();
                    await DeleteContactMenu();
                    break;
                case Enums.ContactMenuOptions.Exit:
                    AnsiConsole.Clear();
                    return;
            }
        }
    }

    private async Task ViewAllContactsMenu()
    {
        var contacts = await _phoneBookService.GetAllContactsAsync();

        if (contacts.Count == 0)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]No contacts found. Please create a contact first[/]");
            return;
        }

        var table = contacts.ToSpectreTable();
        AnsiConsole.Write(table);

        UserInput.PressAnyKeyToContinue();
    }

    private async Task UpdateContactMenu()
    {
        var contacts = await _phoneBookService.GetAllContactsAsync();

        if (contacts.Count == 0)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]No contacts found. Please create a contact first[/]");
            return;
        }

        var selectedContact = UserInput.GetContactSelectionInput("Select the contact you wish to modify:", contacts);

        string? name = selectedContact.Name;
        string? email = selectedContact.Email;
        string? phoneNumber = selectedContact.PhoneNumber;

        while (true)
        {
            AnsiConsole.MarkupLine($"[cyan]Selected Contact: \nName: {selectedContact.Name}, Email: {selectedContact.Email}, Phone Number: {selectedContact.PhoneNumber}\n[/]");
            AnsiConsole.MarkupLine($"[cyan]Modified Contact: \nName: {name}, Email: {email}, Phone Number: {phoneNumber}\n[/]");
            var input = UserInput.GetUpdateContactOptionInput("Select the field you wish to modify:");
            switch (input)
            {
                case Enums.UpdateContactOptions.UpdateName:
                    name = UserInput.GetValidNameInput("Enter a new name for your contact.");
                    if (name == null)
                    {
                        name = selectedContact.Email;
                        break;
                    }
                    break;
                case Enums.UpdateContactOptions.UpdateEmail:
                    email = UserInput.GetValidEmailInput("Enter a new email for your contact.");
                    if (email == null)
                    {
                        email = selectedContact.Email;
                        break;
                    }
                    if (!await _phoneBookService.IsEmailAvailableAsync(email)) AnsiConsole.MarkupLine("[red]That email is already registered[/]");
                    break;
                case Enums.UpdateContactOptions.UpdatePhoneNumber:
                    phoneNumber = UserInput.GetValidPhoneNumberInput("Enter a new phone number for your contact.", "ES");
                    if (phoneNumber == null)
                    {
                        phoneNumber = selectedContact.PhoneNumber;
                        break;
                    }
                    break;
                case Enums.UpdateContactOptions.Confirm:
                    selectedContact.Name = name;
                    selectedContact.Email = email;
                    selectedContact.PhoneNumber = phoneNumber;

                    var updateResult = await _phoneBookService.UpdateContactAsync(selectedContact);
                    AnsiConsole.Clear();

                    if (updateResult.success)
                    {
                        AnsiConsole.MarkupLine("[green]Contact succesfully updated[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]{updateResult.errorMessage}[/]");
                    }
                    return;
                case Enums.UpdateContactOptions.Cancel:
                    AnsiConsole.Clear();
                    return;
            }
            AnsiConsole.Clear();
        }
    }

    private async Task DeleteContactMenu()
    {
        var contacts = await _phoneBookService.GetAllContactsAsync();

        if (contacts.Count == 0)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]No contacts found. Please create a contact first[/]");
            return;
        }

        var selectedContact = UserInput.GetContactSelectionInput("Select the contact you to delete:", contacts);

        var delResult = await _phoneBookService.DeleteContactByIdAsync(selectedContact.ContactId);

        AnsiConsole.Clear();
        if (delResult.success)
        {
            AnsiConsole.MarkupLine("[green]Contact successfully deleted.[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]{delResult.errorMessage}[/]");
        }
    }
}
