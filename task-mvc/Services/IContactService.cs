using task_mvc.Models;

namespace task_mvc.Services;

public interface IContactService
{
	/// <summary>
	/// Adds contact to the db.
	/// </summary>
	/// <param name="contact"><see cref="Contact"/> object to add.</param>
	public void AddContact(Contact contact);

	/// <summary>
	/// Add contacts to db in bulk.
	/// </summary>
	/// <param name="contacts">List of <see cref="Contact"/> objects to add.</param>
	public void AddContactsRange(IEnumerable<Contact> contacts);

	/// <summary>
	/// Update Contact with new values.
	/// </summary>
	/// <param name="contact">Updated instance.</param>
	public void UpdateContact(Contact contact);

	/// <summary>
	/// Delete the Contact object from db by id.
	/// </summary>
	/// <param name="id">Id of <see cref="Contact"/> entry to delete.</param>
	public void DeleteContactById(int id);

	/// <summary>
	/// Get Contact object from db by id.
	/// </summary>
	/// <param name="id">Id of <see cref="Contact"/> to retreive.</param>
	/// <returns></returns>
	public Contact? GetContact(int id);

	/// <summary>
	/// Gets list of <see cref="Contact"/> objects from db.
	/// </summary>
	/// <returns>List of Contacts.</returns>
	public List<Contact> GetContacts();
}
