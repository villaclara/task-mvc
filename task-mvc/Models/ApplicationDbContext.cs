using Microsoft.EntityFrameworkCore;

namespace task_mvc.Models;

public class ApplicationDbContext : DbContext
{
	public DbSet<Contact> Contacts { get; set; }

	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
		: base(options)
	{

	}
}
