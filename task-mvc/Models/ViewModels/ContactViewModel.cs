using System.ComponentModel.DataAnnotations;

namespace task_mvc.Models.ViewModels;

public record class ContactViewModel
{
	public int Id { get; set; }

	/// <summary>
	/// Gets or sets Name.
	/// </summary>
	[Required(ErrorMessage = "Please enter name.")]
	public string Name { get; set; } = null!;

	/// <summary>
	/// Gets or sets BirthDate (<see cref="DateOnly"/> format).
	/// </summary>
	[Required(ErrorMessage = "Please enter correct date in yyyy-mm-dd format."), DataType(DataType.Date)]
	public DateOnly BirthDate { get; set; }

	/// <summary>
	/// Gets or sets whether the person is married.
	/// </summary>
	[Required(ErrorMessage = "Please enter True/False.")]
	public bool Married { get; set; }

	/// <summary>
	/// Gets or sets Phone.
	/// </summary>
	[Required]
	[RegularExpression(@"^[\d\+\-\s]{7,20}$", ErrorMessage = "Phone must be 7–20 digits")]
	public string Phone { get; set; } = null!;

	/// <summary>
	/// Gets or sets Salary.
	/// </summary>
	[Required]
	public decimal Salary { get; set; }
}
