using Microsoft.AspNetCore.Mvc;
using task_mvc.Helpers;
using task_mvc.Models;
using task_mvc.Models.ViewModels;
using task_mvc.Services;

namespace task_mvc.Controllers;

public class ContactController : Controller
{
	private readonly IContactService _contactService;

	public ContactController(IContactService service)
	{
		_contactService = service;
	}

	public IActionResult Index()
	{
		var contacts = _contactService.GetContacts();
		List<ContactViewModel> result = [];
		foreach (var contact in contacts)
		{
			result.Add(contact.MapToViewModel());
		}
		return View(result);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult UploadCsv(IFormFile csvFile)
	{
		if (csvFile == null || csvFile.Length == 0)
		{
			return View("Error", new Models.ErrorViewModel { RequestId = "File is empty." });
		}

		if (Path.GetExtension(csvFile.FileName)?.ToLowerInvariant() != ".csv")
		{
			return View("Error", new ErrorViewModel { RequestId = "File format is incorrect." });
		}

		try
		{
			List<Contact> contacts = [];
			using var stream = csvFile.OpenReadStream();
			using var reader = new StreamReader(stream);
			string? line;
			while ((line = reader.ReadLine()) != null)
			{
				string[] obj = line.Split(',');
				var contact = new Contact()
				{
					Name = obj[0],
					BirthDate = DateOnly.Parse(obj[1]),
					Married = string.Equals("true", obj[2], StringComparison.InvariantCultureIgnoreCase),
					Phone = obj[3],
					Salary = decimal.Parse(obj[4])
				};

				contacts.Add(contact);
			}

			_contactService.AddContactsRange(contacts);
			return RedirectToAction("Index");
		}
		catch (FormatException ex)
		{
			return View("Error", new ErrorViewModel { RequestId = $"{ex.Message}" });
		}
		catch (Exception)
		{
			return View("Error", new ErrorViewModel { RequestId = "Internal error when adding csvs to db." });
		}
	}

	[HttpPost]
	public IActionResult Update(int id, [FromBody] ContactViewModel model)
	{
		if (!TryValidateModel(model))
		{
			var errors = ModelState.Values.SelectMany(v => v.Errors)
										  .Select(e => e.ErrorMessage);
			return BadRequest(errors);
		}

		var contact = _contactService.GetContact(id);
		if (contact == null)
		{
			return NotFound();
		}

		contact.Name = model.Name;
		contact.BirthDate = model.BirthDate;
		contact.Married = model.Married;
		contact.Phone = model.Phone;
		contact.Salary = model.Salary;

		_contactService.UpdateContact(contact);
		return Ok();
	}

	[HttpGet]
	public IActionResult Update() => View(model: new ContactViewModel());

	[HttpPost]
	public IActionResult Delete(int id)
	{
		_contactService.DeleteContactById(id);
		return Ok();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult AddContact(ContactViewModel model)
	{
		if (!TryValidateModel(model))
		{
			return View("Error", new ErrorViewModel { RequestId = "Incorrect values when adding." });
		}

		var contact = model.MapToModel();

		try
		{
			_contactService.AddContact(contact);
			return RedirectToAction("Index");
		}
		catch
		{
			return View("Error", new ErrorViewModel { RequestId = "Internal error when adding new contact." });
		}

	}
}
