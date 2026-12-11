using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Services;

internal class PhoneBookService(PhoneBookRepository phoneBookRepository)
{
    private readonly PhoneBookRepository _phoneBookRepository = phoneBookRepository;

    public async Task<(bool success, string errorMessage)> CreateContactAsync(string name, string email, string phoneNumber)
    {
        if (!await IsEmailAvailableAsync(email))
        {
            return (false, "That email already exists.");
        }

        var contact = new Contact
        {
            Name = name,
            Email = email,
            PhoneNumber = phoneNumber
        };

        await _phoneBookRepository.CreateContactAsync(contact);
        return (true, "");
    }

    public async Task<(bool success, string errorMessage)> UpdateContactAsync(Contact contact)
    {
        if (!await IsEmailAvailableAsync(contact.Email, contact.ContactId))
        {
            return (false, "That email already exists.");
        }

        if (!await _phoneBookRepository.UpdateContactAsync(contact))
        {
            return (false, "An unexpected error happened, please try again.");
        }

        return (true, "");
    }

    public async Task<(bool success, string errorMessage)> DeleteContactByIdAsync(int id)
    {
        if (!await _phoneBookRepository.DeleteContactByIdAsync(id))
        {
            return (false, "An unexpected error happened, please try again.");
        }

        return (true, "");
    }

    public async Task<bool> IsEmailAvailableAsync(string email, int? excludingContactId = null) => !await _phoneBookRepository.EmailExistsAsync(email, excludingContactId);
    public async Task<Contact?> GetContactByIdAsync(int id) => await _phoneBookRepository.GetContactByIdAsync(id);
    public async Task<List<Contact>> GetAllContactsAsync() => await _phoneBookRepository.GetAllContactsAsync();
}
