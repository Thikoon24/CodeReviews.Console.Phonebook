using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;

namespace PhoneBook.Data;

internal class PhoneBookRepository(DbContextOptions<PhoneBookContext> options)
{
    private readonly DbContextOptions<PhoneBookContext> _options = options;

    public async Task CreateContactAsync(Contact contact)
    {
        using var db = new PhoneBookContext(_options);

        db.Add(contact);

        await db.SaveChangesAsync();
    }

    public async Task<List<Contact>> GetAllContactsAsync()
    {
        using var db = new PhoneBookContext(_options);

        return await db.Contacts.ToListAsync() ?? new List<Contact>();
    }

    public async Task<Contact?> GetContactByIdAsync(int id)
    {
        using var db = new PhoneBookContext(_options);

        return await db.Contacts.FindAsync(id);
    }

    public async Task<bool> UpdateContactAsync(Contact updatedContact)
    {
        using var db = new PhoneBookContext(_options);

        var contact = await db.Contacts.FindAsync(updatedContact.ContactId);

        if (contact is null)
            return false;

        contact.Name = updatedContact.Name;
        contact.Email = updatedContact.Email;
        contact.PhoneNumber = updatedContact.PhoneNumber;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteContactByIdAsync(int id)
    {
        using var db = new PhoneBookContext(_options);

        var contact = await db.Contacts.FindAsync(id);

        if (contact is null)
            return false;

        db.Remove(contact);

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludingContactId = null)
    {
        using var db = new PhoneBookContext(_options);

        return await db.Contacts.AnyAsync(contact => contact.Email == email && (!excludingContactId.HasValue || contact.ContactId != excludingContactId.Value));
    }
}