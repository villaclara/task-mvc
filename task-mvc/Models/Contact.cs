using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace task_mvc.Models;

public class Contact
{
	public int Id { get; set; }

	[Required]
	public string Name { get; set; } = null!;

	[Required, DataType(DataType.Date)]
	public DateOnly BirthDate { get; set; }

	[Required]
	public bool Married { get; set; }

	[Required, DataType(DataType.PhoneNumber)]
	public string Phone { get; set; } = null!;

	[Required, Precision(18, 2)]
	public decimal Salary { get; set; }
}
