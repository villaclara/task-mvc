using task_mvc.Models;
using task_mvc.Models.ViewModels;

namespace task_mvc.Helpers;

public static class ContactMapper
{
	public static Contact MapToModel(this ContactViewModel vm) =>
		new()
		{
			Id = vm.Id,
			Name = vm.Name,
			BirthDate = vm.BirthDate,
			Married = vm.Married,
			Phone = vm.Phone,
			Salary = vm.Salary,
		};

	public static ContactViewModel MapToViewModel(this Contact contact) =>
		new()
		{
			Id = contact.Id,
			Name = contact.Name,
			BirthDate = contact.BirthDate,
			Married = contact.Married,
			Phone = contact.Phone,
			Salary = contact.Salary,
		};
}
