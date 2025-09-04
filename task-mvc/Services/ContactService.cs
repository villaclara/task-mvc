using task_mvc.Models;

namespace task_mvc.Services;

public class ContactService : IContactService
{
	private readonly ApplicationDbContext _context;

	public ContactService(ApplicationDbContext context)
	{
		_context = context;
	}

	/// <inheritdoc/>
	public void AddContact(Contact contact)
	{
		_context.Contacts.Add(contact);
		_context.SaveChanges();
	}

	/// <inheritdoc/>
	public void AddContactsRange(IEnumerable<Contact> contacts)
	{
		_context.Contacts.AddRange(contacts);
		_context.SaveChanges();
	}

	/// <inheritdoc/>
	public void DeleteContactById(int id)
	{
		var contact = _context.Contacts.FirstOrDefault(c => c.Id == id);
		if (contact != null)
		{
			_context.Contacts.Remove(contact);
			_context.SaveChanges();
		}
	}

	/// <inheritdoc/>
	public Contact? GetContact(int id) =>
		_context.Contacts.FirstOrDefault(c => c.Id == id);

	/// <inheritdoc/>
	public List<Contact> GetContacts() =>
		_context.Contacts.ToList() ?? [];

	/// <inheritdoc/>
	public void UpdateContact(Contact contact)
	{
		_context.Contacts.Update(contact);
		_context.SaveChanges();
	}
}
